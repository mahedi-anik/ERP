using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using FluentValidation;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Transactions.Adjustments;

public class UpdateAdjustmentCommandHandler(
    ILogger<UpdateAdjustmentCommandHandler> logger,
    IValidator<UpdateAdjustmentCommand> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository,
    IAdjustmentDomainService adjustmentDomainService
) : IRequestHandler<UpdateAdjustmentCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateAdjustmentCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await genericRepository.BeginTransactionAsync();

            var adjustment = await adjustmentDomainService.UpdateAdjustment(command: command);

            await genericRepository.CommitAsync();

            var response = ClassExtensions.Map<AdjustmentResponse>(adjustment);

            return ServiceResponse.BuildSuccessResponse(response, authCtx.RequestUri);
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
