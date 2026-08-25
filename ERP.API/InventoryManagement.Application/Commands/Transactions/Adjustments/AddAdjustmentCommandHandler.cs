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

public class AddAdjustmentCommandHandler(
    ILogger<AddAdjustmentCommandHandler> logger,
    IValidator<AddAdjustmentCommand> validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IAdjustmentDomainService adjustmentDomainService
) : IRequestHandler<AddAdjustmentCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddAdjustmentCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await genericRepository.BeginTransactionAsync();

            var adjustment = await adjustmentDomainService.AddAdjustment(command: command);

            var adjustmentResponse = ClassExtensions.Map<AdjustmentResponse>(adjustment);

            await genericRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(
                result: adjustmentResponse,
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

    #endregion
}
