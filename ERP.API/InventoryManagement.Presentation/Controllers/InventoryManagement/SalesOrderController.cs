using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.SalesOrders;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.SalesOrders;
using InventoryManagement.Application.Queries.Stock;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class SalesOrderController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetSalesOrder)]
    public async Task<QueryRecordResponse<SalesOrderResponse>> GetSalesOrder(
        [FromQuery] GetSalesOrderQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetSalesOrders)]
    public async Task<QueryRecordsResponse<SalesOrderResponse>> GetSalesOrders(
        [FromQuery] GetSalesOrdersQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetSalesOrdersByBranch)]
    public async Task<QueryRecordsResponse<SalesOrderResponse>> GetSalesOrdersByBranch(
        [FromQuery] GetSalesOrdersByBranchQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateSalesOrder)]
    public async Task<ServiceResponse> CreateSalesOrder(CreateSalesOrderCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateSalesOrder)]
    public async Task<ServiceResponse> UpdatePurchaseOrder(UpdateSalesOrderCommand command)
    {
        return await mediator.Send(command);
    }
    [HttpGet(EndpointRoutes.Action_GetStockAvailability)]
    public async Task<StockAvailabilityResponse> GetStockAvailability(
        [FromQuery] GetStockAvailabilityQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetAllStocksByBranch)]
    public async Task<List<StockAvailabilityResponse>> GetAllStocksByBranch(
        [FromQuery] GetAllStocksByBranchQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetLowStockProducts)]
    public async Task<List<StockAvailabilityResponse>> GetLowStockProducts(
        [FromQuery] GetLowStockProductsQuery query)
    {
        return await mediator.Send(query);
    }

    #endregion
}
