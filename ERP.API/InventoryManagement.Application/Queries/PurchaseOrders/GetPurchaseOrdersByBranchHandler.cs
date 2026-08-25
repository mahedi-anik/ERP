using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrdersByBranchHandler(
    ILogger<GetPurchaseOrdersByBranchHandler> logger,
    GetPurchaseOrdersByBranchValidator validator,
    IPurchaseOrderRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetPurchaseOrdersByBranchQuery, QueryRecordsResponse<PurchaseOrderResponse>>
{
    #region Methods
    public async Task<QueryRecordsResponse<PurchaseOrderResponse>> Handle(
        GetPurchaseOrdersByBranchQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetPurchaseOrdersByBranch(branchId: request.BranchId);

            var count = result.Count;
            var purchaseOrdersResponse = mapper.Map<PurchaseOrderResponse[]>(result.purchaseOrders);

            return QueryRecordsResponse<PurchaseOrderResponse>.BuildSuccessResponse(
                count: count,
                records: purchaseOrdersResponse,
                requestUri: authCtx.RequestUri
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
    #endregion
}
