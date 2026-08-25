using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.UnitOfMeasurements;

public class CreateUnitOfMeasurementHandler(
    ILogger<CreateUnitOfMeasurementHandler> logger,
    CreateUnitOfMeasurementValidator validator,
    IUnitOfMeasurementRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateUnitOfMeasurementCommand, ServiceResponse>
{
    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateUnitOfMeasurementCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var uom = mapper.Map<UnitOfMeasurement>(command);

            var result = await repository.CreateUnitOfMeasurement(uom);

            var uomResponse = mapper.Map<UnitOfMeasurementResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                uomResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(
                ex.Message,
                authenticationContextProvider.GetAuthenticationContext().RequestUri
            );
        }
    }
    #endregion
}
