using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.PurchaseOrders;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Products;
using InventoryManagement.Application.Queries.PurchaseOrders;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class PurchaseOrderController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetPurchaseOrder)]
    public async Task<QueryRecordResponse<PurchaseOrderResponse>> GetPurchaseOrder(
        [FromQuery] GetPurchaseOrderQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetPurchaseOrders)]
    public async Task<QueryRecordsResponse<PurchaseOrderResponse>> GetPurchaseOrders(
        [FromQuery] GetPurchaseOrdersQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetPurchaseOrdersByBranch)]
    public async Task<QueryRecordsResponse<PurchaseOrderResponse>> GetPurchaseOrdersByBranch(
        [FromQuery] GetPurchaseOrdersByBranchQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreatePurchaseOrder)]
    public async Task<ServiceResponse> CreatePurchaseOrder(CreatePurchaseOrderCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdatePurchaseOrder)]
    public async Task<ServiceResponse> UpdatePurchaseOrder(UpdatePurchaseOrderCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
