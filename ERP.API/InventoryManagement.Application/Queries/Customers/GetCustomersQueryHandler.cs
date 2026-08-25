using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Customers;

public class GetCustomersQueryHandler(
    ILogger<GetCustomersQueryHandler> logger,
    GetCustomersQueryValidator validator,
    ICustomerRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetCustomersQuery, QueryRecordsResponse<CustomerResponse>>
{
    public async Task<QueryRecordsResponse<CustomerResponse>> Handle(
        GetCustomersQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetCustomers(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var customerResponse = mapper.Map<CustomerResponse[]>(result.customers);

            return QueryRecordsResponse<CustomerResponse>.BuildSuccessResponse(
                count: result.Count,
                records: customerResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<CustomerResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
