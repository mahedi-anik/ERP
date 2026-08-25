using Base.Application.Attributes;
using Base.Shared.Constants;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Base.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[ControllerName("Base.Query")]
public class QueryController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
    : ControllerBase
{
    [HttpGet(EndpointRoutes.Action_Ping)]
    public async Task<string> Ping()
    {
        return "I am alive.";
    }
}
