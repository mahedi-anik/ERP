using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using FluentValidation;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class AddDepositCommandHandler(
    ILogger<AddDepositCommandHandler> logger,
    IValidator<AddDepositCommand> validator,
    IGenericRepository genericRepository,
    IMapper mapper,
    IAuthenticationContextProvider authenticationContextProvider,
    IPaymentTransactionService paymentTransactionService,
    IDashboardDomainService dashboardDomainService,
    IWorkFlowTranService workFlowTranService
) : IRequestHandler<AddDepositCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddDepositCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var deposit = PrepareDeposit(command);

            await genericRepository.BeginTransactionAsync();

            await genericRepository.InsertAsync(deposit);

            //await paymentTransactionService.DoDepositTransaction(
            //    depositDate: deposit.DepositDate,
            //    depositItems: [.. deposit.Items]
            //);

            #region WF & Notification

            command.WFTransactionModel.SourceId = deposit.Id;
            command.WFTransactionModel.CurrentUserId = authCtx.User.Id;
            command.WFTransactionModel.Variables = [deposit, deposit.Items];

            command.Entity = deposit;
            var status = await workFlowTranService.DoWorkFlowTransaction(command);
            deposit.Status = status;

            #endregion

            await dashboardDomainService.DeleteDashboard(
                organizationId: authCtx.GetOrganizationId()
            );

            await genericRepository.CommitAsync();

            var depositResponse = ClassExtensions.Map<DepositResponse>(deposit);

            return ServiceResponse.BuildSuccessResponse(
                result: depositResponse,
                requestUri: authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(exception: ex, message: "{Message}", args: ex.Message);

            await genericRepository.RollbackAsync();
            throw;
        }
    }

    private Deposit PrepareDeposit(AddDepositCommand command)
    {
        var deposit = mapper.Map<Deposit>(command);

        foreach (var item in deposit.Items)
        {
            item.Id = Guid.NewGuid().ToString();
            item.Deposit = deposit;
        }

        return deposit;
    }

    #endregion
}
