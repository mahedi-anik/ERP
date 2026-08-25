using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.ProductCategories;

public class GetProductCategoriesQueryHandler(
    ILogger<GetProductCategoriesQueryHandler> logger,
    GetProductCategoriesQueryValidator validator,
    IProductCategoryRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetProductCategoriesQuery, QueryRecordsResponse<ProductCategoryResponse>>
{
    public async Task<QueryRecordsResponse<ProductCategoryResponse>> Handle(
        GetProductCategoriesQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetProductCategories(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var categoryResponse = mapper.Map<ProductCategoryResponse[]>(result.productCategories);

            return QueryRecordsResponse<ProductCategoryResponse>.BuildSuccessResponse(
                count: result.Count,
                records: categoryResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<ProductCategoryResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
