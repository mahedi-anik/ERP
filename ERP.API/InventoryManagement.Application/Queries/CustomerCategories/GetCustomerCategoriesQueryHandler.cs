using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.CustomerCategories;

public class GetCustomerCategoriesQueryHandler(
    ILogger<GetCustomerCategoriesQueryHandler> logger,
    GetCustomerCategoriesQueryValidator validator,
    ICustomerCategoryRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetCustomerCategoriesQuery, QueryRecordsResponse<CustomerCategoryResponse>>
{
    public async Task<QueryRecordsResponse<CustomerCategoryResponse>> Handle(
        GetCustomerCategoriesQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetCustomerCategories(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var categoriesResponse = mapper.Map<CustomerCategoryResponse[]>(result.customerCategories);

            return QueryRecordsResponse<CustomerCategoryResponse>.BuildSuccessResponse(
                count: result.Count,
                records: categoriesResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<CustomerCategoryResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
