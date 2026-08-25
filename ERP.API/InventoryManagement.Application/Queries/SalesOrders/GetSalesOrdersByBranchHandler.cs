using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrdersByBranchHandler(
    ILogger<GetSalesOrdersByBranchHandler> logger,
    GetSalesOrdersByBranchValidator validator,
    ISalesOrderRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetSalesOrdersByBranchQuery, QueryRecordsResponse<SalesOrderResponse>>
{
    #region Methods
    public async Task<QueryRecordsResponse<SalesOrderResponse>> Handle(
        GetSalesOrdersByBranchQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetSalesOrdersByBranch(branchId: request.BranchId);

            var count = result.Count;
            var salesOrdersResponse = mapper.Map<SalesOrderResponse[]>(result.salesOrders);

            return QueryRecordsResponse<SalesOrderResponse>.BuildSuccessResponse(
                count: count,
                records: salesOrdersResponse,
                requestUri: authCtx.RequestUri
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
    #endregion
}
