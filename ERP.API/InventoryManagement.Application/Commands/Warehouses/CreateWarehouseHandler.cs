using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Warehouses;

public class CreateWarehouseHandler(
    ILogger<CreateWarehouseHandler> logger,
    CreateWarehouseValidator validator,
    IWarehouseRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateWarehouseCommand, ServiceResponse>
{
    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateWarehouseCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var warehouse = mapper.Map<Warehouse>(command);

            var result = await repository.CreateWarehouse(warehouse);

            var warehouseResponse = mapper.Map<WarehouseResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                warehouseResponse,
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
