using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrderQueryHandler(
    ILogger<GetSalesOrderQueryHandler> logger,
    GetSalesOrderQueryValidator validator,
    ISalesOrderRepository repository,
    ISalesOrderDetailRepository salesOrderDetailRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetSalesOrderQuery, QueryRecordResponse<SalesOrderResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<SalesOrderResponse>> Handle(
        GetSalesOrderQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var salesOrderResponse = mapper.Map<SalesOrderResponse>(result);
            var salesOrderDetails = await salesOrderDetailRepository.FilterAsync(f =>
                f.SalesOrderId == request.Id
            );
            salesOrderResponse.SalesOrderDetails = mapper.Map<
                List<SalesOrderDetailResponse>
            >(salesOrderDetails);

            return QueryRecordResponse<SalesOrderResponse>.BuildSuccessResponse(
                salesOrderResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<SalesOrderResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
