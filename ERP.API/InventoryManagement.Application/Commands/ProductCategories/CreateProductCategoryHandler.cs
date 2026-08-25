using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.ProductCategories;

public class CreateProductCategoryHandler(
    ILogger<CreateProductCategoryHandler> logger,
    CreateProductCategoryValidator validator,
    IProductCategoryRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<CreateProductCategoryCommand, ServiceResponse>
{
    #region Methods
    public async Task<ServiceResponse> Handle(
        CreateProductCategoryCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var category = mapper.Map<ProductCategory>(command);

            var result = await repository.CreateProductCategory(category);

            var categoryResponse = mapper.Map<ProductCategoryResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                categoryResponse,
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