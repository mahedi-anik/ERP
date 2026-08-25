using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Warehouses;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Warehouses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class WarehouseController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetWarehouse)]
    public async Task<QueryRecordResponse<WarehouseResponse>> GetWarehouse(
        [FromQuery] GetWarehouseQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetWarehouses)]
    public async Task<QueryRecordsResponse<WarehouseResponse>> GetWarehouses(
        [FromQuery] GetWarehousesQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateWarehouse)]
    public async Task<ServiceResponse> CreateWarehouse(CreateWarehouseCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateWarehouse)]
    public async Task<ServiceResponse> UpdateWarehouse(UpdateWarehouseCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
