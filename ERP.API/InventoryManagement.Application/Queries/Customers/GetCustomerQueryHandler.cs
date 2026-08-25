using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Customers;

public class GetCustomerQueryHandler(
    ILogger<GetCustomerQueryHandler> logger,
    GetCustomerQueryValidator validator,
    ICustomerRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetCustomerQuery, QueryRecordResponse<CustomerResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<CustomerResponse>> Handle(
        GetCustomerQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var customerResponse = mapper.Map<CustomerResponse>(result);

            return QueryRecordResponse<CustomerResponse>.BuildSuccessResponse(
                customerResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<CustomerResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
