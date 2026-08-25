using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Commands.ProductBrands;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.ProductCategories;

public class UpdateProductBrandHandler(
    ILogger<UpdateProductBrandHandler> logger,
    UpdateProductBrandValidator validator,
    IProductBrandRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateProductBrandCommand, ServiceResponse>
{
    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateProductBrandCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();
            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var brand = mapper.Map<ProductBrand>(command);

            var result = await repository.UpdateProductBrand(brand);
            var brandResponse = mapper.Map<ProductBrandResponse>(result);

            return ServiceResponse.BuildSuccessResponse(brandResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
