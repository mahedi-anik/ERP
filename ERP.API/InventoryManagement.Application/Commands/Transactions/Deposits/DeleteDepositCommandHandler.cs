using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using FluentValidation;
using InventoryManagement.Application.Services.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class DeleteDepositCommandHandler(
    ILogger<DeleteDepositCommandHandler> logger,
    IValidator<DeleteDepositCommand> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IPaymentTransactionService paymentTransactionService,
    IDashboardDomainService dashboardDomainService
) : IRequestHandler<DeleteDepositCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        DeleteDepositCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await genericRepository.BeginTransactionAsync();

            // Include Deposit line items.
            Func<IQueryable<Deposit>, IIncludableQueryable<Deposit, object>> includes = query =>
                query.Include(r => r.Items);

            var deposit = await genericRepository.FindAsync(id: command.Id, includes: includes);

            await paymentTransactionService.DeletePaymentTransaction(deposit.Id);

            genericRepository.RemoveRange([.. deposit.Items]);

            var result = await genericRepository.DeleteAsync(deposit);

            await dashboardDomainService.DeleteDashboard(
                organizationId: authCtx.GetOrganizationId()
            );

            await genericRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(result, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await genericRepository.RollbackAsync();
            throw;
        }
    }

    #endregion
}
