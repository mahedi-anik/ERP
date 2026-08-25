using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using Identity.Application.Commands.OrganizationSettings;
using Identity.Application.DTOs.Responses;
using Identity.Application.Queries.OrganizationSettings;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class OrganizationSettingController(IMediator mediator) : ControllerBase
{
    #region Methods

    /// <summary>
    /// Get details of an existing organization payment rule.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetOrganizationSetting)]
    public async Task<QueryRecordResponse<OrganizationSettingResponse>> GetOrganizationSetting(
        [FromQuery] GetOrganizationSettingQuery query
    )
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Get details of an existing organization payment rule by Organization Id.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetOrganizationSettingByOrganizationId)]
    public async Task<
        QueryRecordResponse<OrganizationSettingResponse>
    > GetOrganizationSettingByOrganizationId(
        [FromQuery] GetOrganizationSettingByOrganizationIdQuery query
    )
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Get a paginated list of organizations. Only super admins can access the full list of organizations.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetOrganizationSettings)]
    public async Task<
        QueryRecordsResponse<OrganizationSettingResponse>
    > GetOrganizationOrganizationSettings([FromQuery] GetOrganizationSettingsQuery query)
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Add a new organization. Only super admins can access this.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpPost(EndpointRoutes.Action_SetOrganizationSetting)]
    public async Task<ServiceResponse> SetOrganizationSetting(
        [FromBody] SetOrganizationSettingCommand command
    )
    {
        return await mediator.Send(command);
    }

    #endregion
}
