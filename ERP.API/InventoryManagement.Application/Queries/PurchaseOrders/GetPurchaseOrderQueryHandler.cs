using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrderQueryHandler(
    ILogger<GetPurchaseOrderQueryHandler> logger,
    GetPurchaseOrderQueryValidator validator,
    IPurchaseOrderRepository repository,
    IPurchaseOrderDetailRepository purchaseOrderDetailRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetPurchaseOrderQuery, QueryRecordResponse<PurchaseOrderResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<PurchaseOrderResponse>> Handle(
        GetPurchaseOrderQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var purchaseOrderResponse = mapper.Map<PurchaseOrderResponse>(result);
            var purchaseOrderDetails = await purchaseOrderDetailRepository.FilterAsync(f =>
                f.PurchaseOrderId == request.Id
            );
            purchaseOrderResponse.PurchaseOrderDetails = mapper.Map<
                List<PurchaseOrderDetailResponse>
            >(purchaseOrderDetails);

            return QueryRecordResponse<PurchaseOrderResponse>.BuildSuccessResponse(
                purchaseOrderResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<PurchaseOrderResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
