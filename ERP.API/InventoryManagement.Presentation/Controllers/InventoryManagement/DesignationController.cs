using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Designations;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Designations;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class DesignationController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetDesignation)]
    public async Task<QueryRecordResponse<DesignationResponse>> GetDesignation(
        [FromQuery] GetDesignationQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetDesignations)]
    public async Task<QueryRecordsResponse<DesignationResponse>> GetDesignations(
        [FromQuery] GetDesignationsQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetDesignationsByDepartment)]
    public async Task<QueryRecordsResponse<DesignationResponse>> GetDesignationsByDepartment(
        [FromQuery] GetDesignationsByDepartmentQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateDesignation)]
    public async Task<ServiceResponse> CreateDesignation(CreateDesignationCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateDesignation)]
    public async Task<ServiceResponse> UpdateDesignation(UpdateDesignationCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
