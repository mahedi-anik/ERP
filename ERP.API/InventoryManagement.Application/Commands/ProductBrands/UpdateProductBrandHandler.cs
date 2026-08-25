using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.Commands.ProductCategories;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.ProductBrands;

public class UpdateProductCategoryHandler(
    ILogger<UpdateProductCategoryHandler> logger,
    UpdateProductCategoryValidator validator,
    IProductCategoryRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateProductCategoryCommand, ServiceResponse>
{
    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateProductCategoryCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();
            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var category = mapper.Map<ProductCategory>(command);

            var result = await repository.UpdateProductCategory(category);
            var categoryResponse = mapper.Map<ProductCategoryResponse>(result);

            return ServiceResponse.BuildSuccessResponse(categoryResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
