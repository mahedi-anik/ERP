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

namespace InventoryManagement.Application.Commands.Transactions.Adjustments;

public class DeleteAdjustmentCommandHandler(
    ILogger<DeleteAdjustmentCommandHandler> logger,
    IValidator<DeleteAdjustmentCommand> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IPaymentTransactionService paymentTransactionService,
    IDashboardDomainService dashboardDomainService
) : IRequestHandler<DeleteAdjustmentCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        DeleteAdjustmentCommand command,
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
            Func<IQueryable<Adjustment>, IIncludableQueryable<Adjustment, object>> includes =
                query => query.Include(r => r.Items);

            var adjustment = await genericRepository.FindAsync(id: command.Id, includes: includes);

            genericRepository.RemoveRange([.. adjustment.Items]);

            await paymentTransactionService.DeletePaymentTransaction(adjustment.Id);

            var result = await genericRepository.DeleteAsync(adjustment);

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
