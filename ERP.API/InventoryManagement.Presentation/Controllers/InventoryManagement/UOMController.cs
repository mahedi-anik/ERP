using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.UnitOfMeasurements;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.UnitOfMeasurements;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class UOMController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetUOM)]
    public async Task<QueryRecordResponse<UnitOfMeasurementResponse>> GetUOM(
        [FromQuery] GetUnitOfMeasurementQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetUOMs)]
    public async Task<QueryRecordsResponse<UnitOfMeasurementResponse>> GetUOMs(
        [FromQuery] GetUnitOfMeasurementsQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateUOM)]
    public async Task<ServiceResponse> CreateUOM(CreateUnitOfMeasurementCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateUOM)]
    public async Task<ServiceResponse> UpdateUOM(UpdateUnitOfMeasurementCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
