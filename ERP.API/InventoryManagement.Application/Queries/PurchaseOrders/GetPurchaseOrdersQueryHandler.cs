using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrdersQueryHandler(
    ILogger<GetPurchaseOrdersQueryHandler> logger,
    GetPurchaseOrdersQueryValidator validator,
    IPurchaseOrderRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetPurchaseOrdersQuery, QueryRecordsResponse<PurchaseOrderResponse>>
{
    public async Task<QueryRecordsResponse<PurchaseOrderResponse>> Handle(
        GetPurchaseOrdersQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetPurchaseOrders(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var purchaseOrderResponse = mapper.Map<PurchaseOrderResponse[]>(result.purchaseOrders);

            return QueryRecordsResponse<PurchaseOrderResponse>.BuildSuccessResponse(
                count: result.Count,
                records: purchaseOrderResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<PurchaseOrderResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
