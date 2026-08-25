using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using Identity.Application.Commands.Features;
using Identity.Application.DTOs.Responses;
using Identity.Application.Queries.AppModules;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class AppModuleController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
    : ControllerBase
{
    #region Ctor

    #endregion

    #region Methods

    #region Query

    [HttpGet(EndpointRoutes.Action_GetAvailableModules)]
    public async Task<QueryRecordsResponse<ModuleResponse>> GetAvailableModules(
        [FromQuery] GetAvailableModulesQuery query
    )
    {
        return await mediator.Send(query);
    }

    #endregion

    #region Command

    [HttpPost(EndpointRoutes.Action_AddFeatureRoleMaps)]
    public async Task<ServiceResponse> AddFeautreRoleMaps(AddFeatureRoleMapsCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion

    #endregion
}
