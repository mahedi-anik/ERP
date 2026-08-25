using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.ProductCategories;

public class GetProductCategoryQueryHandler(
    ILogger<GetProductCategoryQueryHandler> logger,
    GetProductCategoryQueryValidator validator,
    IProductCategoryRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetProductCategoryQuery, QueryRecordResponse<ProductCategoryResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<ProductCategoryResponse>> Handle(
        GetProductCategoryQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var categoryResponse = mapper.Map<ProductCategoryResponse>(result);

            return QueryRecordResponse<ProductCategoryResponse>.BuildSuccessResponse(
                categoryResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<ProductCategoryResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
