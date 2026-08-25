using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.CustomerCategories;

public class GetCustomerCategoryQueryHandler(
    ILogger<GetCustomerCategoryQueryHandler> logger,
    GetCustomerCategoryQueryValidator validator,
    ICustomerCategoryRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetCustomerCategoryQuery, QueryRecordResponse<CustomerCategoryResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<CustomerCategoryResponse>> Handle(
        GetCustomerCategoryQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var categoryResponse = mapper.Map<CustomerCategoryResponse>(result);

            return QueryRecordResponse<CustomerCategoryResponse>.BuildSuccessResponse(
                categoryResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<CustomerCategoryResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
