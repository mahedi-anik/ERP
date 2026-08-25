using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Suppliers;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Suppliers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class SupplierController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetSupplier)]
    public async Task<QueryRecordResponse<SupplierResponse>> GetSupplier(
        [FromQuery] GetSupplierQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetSuppliers)]
    public async Task<QueryRecordsResponse<SupplierResponse>> GetSuppliers(
        [FromQuery] GetSuppliersQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateSupplier)]
    public async Task<ServiceResponse> CreateSupplier(CreateSupplierCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateSupplier)]
    public async Task<ServiceResponse> UpdateSupplier(UpdateSupplierCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
