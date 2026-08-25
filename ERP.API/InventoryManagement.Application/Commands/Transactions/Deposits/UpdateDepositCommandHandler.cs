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
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class UpdateDepositCommandHandler(
    ILogger<UpdateDepositCommandHandler> logger,
    IValidator<UpdateDepositCommand> validator,
    IGenericRepository genericRepository,
    IPaymentTransactionService paymentTransactionService,
    IAuthenticationContextProvider authenticationContextProvider,
    IDashboardDomainService dashboardDomainService,
    IWorkFlowTranService workFlowTranService
) : IRequestHandler<UpdateDepositCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateDepositCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await genericRepository.BeginTransactionAsync();

            // Decide whether to include FeatureRoleMaps or not
            Func<IQueryable<Deposit>, IIncludableQueryable<Deposit, object>> includes = query =>
                query.Include(r => r.Items);

            var deposit = await genericRepository.FindAsync(id: command.Id, includes: includes);

            PrepareDeposit(command: command, deposit: deposit);

            await genericRepository.UpdateAsync(deposit);

            await paymentTransactionService.EditDepositTransaction(deposit);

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

            return ServiceResponse.BuildSuccessResponse(depositResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await genericRepository.RollbackAsync();

            throw;
        }
    }

    private void PrepareDeposit(UpdateDepositCommand command, Deposit deposit)
    {
        ClassExtensions.MapProperties(
            source: command,
            destination: deposit,
            excludedProperties: [nameof(Deposit.Items)]
        );

        if (deposit.Items.Count > 0)
            genericRepository.RemoveRange([.. deposit.Items]);

        foreach (var itemRequest in command.Items)
        {
            var lineItem = new DepositItem();

            ClassExtensions.MapProperties(
                source: itemRequest,
                destination: lineItem,
                excludedProperties: [nameof(DepositItem.Id)]
            );

            deposit.Items.Add(lineItem);
        }
    }

    #endregion
}
