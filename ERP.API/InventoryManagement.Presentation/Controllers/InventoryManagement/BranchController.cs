using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Branches;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Branches;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class BranchController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetBranch)]
    public async Task<QueryRecordResponse<BranchResponse>> GetBranch(
        [FromQuery] GetBranchQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetBranches)]
    public async Task<QueryRecordsResponse<BranchResponse>> GetBranches(
        [FromQuery] GetBranchesQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateBranch)]
    public async Task<ServiceResponse> CreateBranch(CreateBranchCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateBranch)]
    public async Task<ServiceResponse> UpdateBranch(UpdateBranchCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
