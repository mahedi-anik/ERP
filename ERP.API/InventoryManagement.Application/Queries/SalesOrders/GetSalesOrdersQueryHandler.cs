using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrdersQueryHandler(
    ILogger<GetSalesOrdersQueryHandler> logger,
    GetSalesOrdersQueryValidator validator,
    ISalesOrderRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetSalesOrdersQuery, QueryRecordsResponse<SalesOrderResponse>>
{
    public async Task<QueryRecordsResponse<SalesOrderResponse>> Handle(
        GetSalesOrdersQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetSalesOrders(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var salesOrderResponse = mapper.Map<SalesOrderResponse[]>(result.salesOrders);

            return QueryRecordsResponse<SalesOrderResponse>.BuildSuccessResponse(
                count: result.Count,
                records: salesOrderResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<SalesOrderResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
