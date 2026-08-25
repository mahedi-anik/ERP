using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using Identity.Application.Commands.Roles;
using Identity.Application.DTOs.Responses;
using Identity.Application.Queries.Roles;
using Identity.Application.Queries.Users;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequiredAttribute]
//[ControllerName("Identity.Query")]
[Route("api/[controller]")]
public class RoleController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
    : ControllerBase
{
    #region Ctor

    #endregion

    #region Methods

    #region Query

    [HttpGet(EndpointRoutes.Action_GetRole)]
    public async Task<QueryRecordResponse<RoleResponse>> GetRole([FromQuery] GetRoleQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetRoles)]
    public async Task<QueryRecordsResponse<RoleResponse>> GetRoles([FromQuery] GetRolesQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetUserRoles)]
    public async Task<QueryRecordsResponse<AppRole>> GetUserRoles(
        [FromQuery] GetUserRolesQuery query
    )
    {
        return await mediator.Send(query);
    }

    #endregion

    #region Command

    [HttpPost(EndpointRoutes.Action_AddRole)]
    public async Task<ServiceResponse> AddRole(AddRoleCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateRole)]
    public async Task<ServiceResponse> UpdateRole(UpdateRoleCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteRole)]
    public async Task<ServiceResponse> DeleteRole([FromQuery] DeleteRoleCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion

    #endregion
}
