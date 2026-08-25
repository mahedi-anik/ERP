using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Suppliers;

public class UpdateSupplierHandler(
    ILogger<UpdateSupplierHandler> logger,
    UpdateSupplierValidator validator,
    ISupplierRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateSupplierCommand, ServiceResponse>
{

    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateSupplierCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();
            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var supplier = mapper.Map<Supplier>(
                command
            );

            var result = await repository.UpdateSupplier(supplier);
            var supplierResponse = mapper.Map<SupplierResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                supplierResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
