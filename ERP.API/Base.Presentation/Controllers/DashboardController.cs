using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Application.Queries;
using Base.Shared.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Base.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class DashboardController(IMediator mediator)
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetDashboard)]
    public async Task<QueryRecordResponse<DashboardResponse>> GetDashboard(
        [FromQuery] GetDashboardQuery query
    )
    {
        return await mediator.Send(query);
    }

    #endregion
}
