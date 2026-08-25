using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using Identity.Application.Commands.OrganizationScheduleGenerationRules;
using Identity.Application.DTOs.Responses;
using Identity.Application.Queries.OrganizationScheduleGenerationRules;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class OrganizationScheduleGenerationRuleController(IMediator mediator) : ControllerBase
{
    #region Methods

    /// <summary>
    /// Get details of an existing organization payment rule.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetOrganizationScheduleGenerationRule)]
    public async Task<
        QueryRecordResponse<ScheduleGenerationRuleResponse>
    > GetOrganizationScheduleGenerationRule(
        [FromQuery] GetOrganizationScheduleGenerationRuleQuery query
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
    [HttpGet(EndpointRoutes.Action_GetOrganizationScheduleGenerationRules)]
    public async Task<
        QueryRecordsResponse<ScheduleGenerationRuleResponse>
    > GetOrganizationScheduleGenerationRules(
        [FromQuery] GetOrganizationScheduleGenerationRulesQuery query
    )
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Add a new organization. Only super admins can access this.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpPost(EndpointRoutes.Action_AddOrganizationScheduleGenerationRule)]
    public async Task<ServiceResponse> AddOrganizationScheduleGenerationRule(
        [FromBody] AddOrganizationScheduleGenerationRuleCommand command
    )
    {
        return await mediator.Send(command);
    }

    /// <summary>
    /// Update details of an existing organization. Only super admins can access this.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpPut(EndpointRoutes.Action_UpdateOrganizationScheduleGenerationRule)]
    public async Task<ServiceResponse> UpdateOrganization(
        [FromBody] UpdateOrganizationScheduleGenerationRuleCommand command
    )
    {
        return await mediator.Send(command);
    }

    /// <summary>
    /// Delete an existing organization payment rule. Only super admins can access this.
    /// This removes the payment rule.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpDelete(EndpointRoutes.Action_DeleteOrganizationScheduleGenerationRule)]
    public async Task<ServiceResponse> DeleteOrganizationScheduleGenerationRule(
        [FromQuery] DeleteOrganizationScheduleGenerationRuleCommand command
    )
    {
        return await mediator.Send(command);
    }

    #endregion
}
