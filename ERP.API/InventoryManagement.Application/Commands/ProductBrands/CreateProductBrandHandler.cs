using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.ProductBrands;

public class CreateProductBrandHandler(
    ILogger<CreateProductBrandHandler> logger,
    CreateProductBrandValidator validator,
    IProductBrandRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateProductBrandCommand, ServiceResponse>
{
    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateProductBrandCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var brand = mapper.Map<ProductBrand>(command);

            var result = await repository.CreateProductBrand(brand);

            var brandResponse = mapper.Map<ProductBrandResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                brandResponse,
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
