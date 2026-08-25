using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Domain.Entities.MasterData;
using Base.Shared.Constants;
using Identity.Application.Commands.Organizations;
using Identity.Application.DTOs.Responses;
using Identity.Application.Queries.Organizations;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class OrganizationController(IMediator mediator) : ControllerBase
{
    #region Methods

    /// <summary>
    /// Get details of an existing organization.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetOrganization)]
    public async Task<QueryRecordResponse<OrganizationResponse>> GetOrganization(
        [FromQuery] GetOrganizationQuery query
    )
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Get details of the logged-in user's organization.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetLoggedInUserOrganization)]
    public async Task<QueryRecordResponse<OrganizationResponse>> GetLoggedInUserOrganization(
        [FromQuery] GetLoggedInUserOrganizationQuery query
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
    [HttpGet(EndpointRoutes.Action_GetOrganizations)]
    public async Task<QueryRecordsResponse<OrganizationResponse>> GetOrganizations(
        [FromQuery] GetOrganizationsQuery query
    )
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Get a paginated list of organizations with their usage statistics data. Only super admins can access the full list of organizations.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetOrganizationsUsageStatistics)]
    [ResponseCache(Duration = 5)]
    public async Task<
        QueryRecordsResponse<OrganizationUsageStatisticsResponse>
    > GetOrganizationsUsageStatistics([FromQuery] GetOrganizationsUsageStatisticsQuery query)
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Get a list of active, inactive and total count of organizations. Only super admins can access this.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpGet(EndpointRoutes.Action_GetOrganizationStatusCounts)]
    [ResponseCache(Duration = 5)]
    public async Task<QueryRecordsResponse<FieldCount>> GetOrganizationStatusCounts(
        [FromQuery] GetOrganizationStatusCountsQuery query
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
    [HttpPost(EndpointRoutes.Action_AddOrganization)]
    public async Task<ServiceResponse> AddOrganization([FromBody] AddOrganizationCommand command)
    {
        return await mediator.Send(command);
    }

    /// <summary>
    /// Update details of an existing organization. Only super admins can access this.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpPut(EndpointRoutes.Action_UpdateOrganization)]
    public async Task<ServiceResponse> UpdateOrganization(
        [FromBody] UpdateOrganizationCommand command
    )
    {
        return await mediator.Send(command);
    }

    /// <summary>
    /// Delete an existing organization. Only super admins can access this.
    /// This removes all interests, discussions, comments, event filter views, event filter alerts, roles, users of the organization along with active alert notifications for this organization's users.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpDelete(EndpointRoutes.Action_DeleteOrganization)]
    public async Task<ServiceResponse> DeleteOrgSanization(
        [FromQuery] DeleteOrganizationCommand command
    )
    {
        return await mediator.Send(command);
    }

    /// <summary>
    /// Deactivate an existing organization. Only super admins can access this.
    /// This disables all active users and roles along with active alert notifications for this organization's users.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpPut(EndpointRoutes.Action_DeactivateOrganization)]
    public async Task<ServiceResponse> DeactivateOrganization(
        [FromQuery] DeactivateOrganizationCommand command
    )
    {
        return await mediator.Send(command);
    }

    /// <summary>
    /// Reactivate an existing organization. Only super admins can access this.
    /// This reactivates all users and roles of the organization along with event filter alerts and active alert notifications for this organization's users.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [AuthorizationRequired]
    [HttpPut(EndpointRoutes.Action_ReactivateOrganization)]
    public async Task<ServiceResponse> ReactivateOrganization(
        [FromQuery] ReactivateOrganizationCommand command
    )
    {
        return await mediator.Send(command);
    }

    #endregion
}
