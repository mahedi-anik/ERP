using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using Identity.Application.Commands.EntitySubscriptionSettings;
using Identity.Application.DTOs.Responses;
using Identity.Application.Queries.EntitySubscriptionSettings;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
//[AuthorizationNotRequired]
//[ControllerName(name: "EntitySubscriptionSettings")]
[Route("api/[controller]")]
public class EntitySubscriptionSettingsController(IMediator mediator) : ControllerBase
{
    #region Methods

    /// <summary>
    /// Get details of an existing entity subscription setting.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    //[FeatureGuard]
    [HttpGet(EndpointRoutes.Action_GetEntitySubscriptionSetting)]
    public async Task<QueryRecordResponse<EntitySubscriptionSetting>> GetEntitySubscriptionSetting(
        [FromQuery] GetEntitySubscriptionSettingQuery query
    )
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Get a paginated list of entity subscription settings. The settings can exist for a role.
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    //[FeatureGuard]
    [HttpGet(EndpointRoutes.Action_GetEntitySubscriptionSettings)]
    public async Task<
        QueryRecordsResponse<EntitySubscriptionSettingResponse>
    > GetEntitySubscriptionSettings([FromQuery] GetEntitySubscriptionSettingsQuery query)
    {
        return await mediator.Send<QueryRecordsResponse<EntitySubscriptionSettingResponse>>(query);
    }

    [HttpGet(EndpointRoutes.Action_CheckActiveEntitySubscriptionSettings)]
    public async Task<
        QueryRecordsResponse<ActiveEntitySubscriptionResponse>
    > CheckActiveEntitySubscriptionSettings([FromQuery] CheckActiveEntitySubscriptionQuery query)
    {
        return await mediator.Send(query);
    }

    /// <summary>
    /// Add a new entity subscription for a role.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    //[FeatureGuard]
    [HttpPost(EndpointRoutes.Action_AddEntitySubscriptionSettings)]
    public async Task<ServiceResponse> AddEntitySubscriptionSettings(
        [FromBody] AddEntitySubscriptionSettingsCommand command
    )
    {
        return await mediator.Send(command);
    }

    /// <summary>
    /// Remove an existing entity subscription setting for a role.
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    //[FeatureGuard]
    [HttpDelete(EndpointRoutes.Action_RemoveEntitySubscriptionSettings)]
    public async Task<ServiceResponse> RemoveEntitySubscriptionSettings(
        [FromBody] RemoveEntitySubscriptionSettingsCommand command
    )
    {
        return await mediator.Send(command);
    }

    #endregion
}
