using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductsByCategoryHandler(
    ILogger<GetProductsByCategoryHandler> logger,
    GetProductsByCategoryValidator validator,
    IProductRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetProductsByCategoryQuery, QueryRecordsResponse<ProductResponse>>
{
    #region Methods
    public async Task<QueryRecordsResponse<ProductResponse>> Handle(
        GetProductsByCategoryQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetProductsByCategory(
                branchId: request.BranchId,
                categoryId: request.CategoryId
            );

            var count = result.Count;
            var productsResponse = mapper.Map<ProductResponse[]>(result.products);

            return QueryRecordsResponse<ProductResponse>.BuildSuccessResponse(
                count: count,
                records: productsResponse,
                requestUri: authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<ProductResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
