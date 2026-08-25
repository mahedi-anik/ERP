using Base.Application.Attributes;
using Base.Application.DTOs;
using Base.Application.DTOs.Responses;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Workflows;
using Base.Shared.Constants;
using Identity.Application.Commands.WorkFlows;
using Identity.Application.Queries.WorkFlows;
using Identity.Application.Queries.WorkFlowTransactions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
[AuthorizationRequired]
//[ControllerName("Identity.Command")]
[Route("api/[controller]")]
public class WorkFlowController(IMediator mediator, IWorkFlowTranService _wfTranService)
    : ControllerBase
{
    [HttpGet(EndpointRoutes.Action_GetWorkFlow)]
    public async Task<QueryRecordResponse<WorkFlowResponse>> GetById(
        [FromQuery] GetWorkFlowQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetWorkFlows)]
    public async Task<QueryRecordsResponse<WorkFlowResponse>> GetWorkFlows(
        [FromQuery] GetWorkFlowsQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetWorkFlowStatuses)]
    public async Task<QueryRecordsResponse<WorkFlowStatus>> GetWFStatuses(
        [FromQuery] GetWorkFlowStatusesQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(nameof(GetWFTranForCurrentUser))]
    public async Task<QueryRecordResponse<WorkFlowForUserResponse>> GetWFTranForCurrentUser(
        GetWorkFlowTransactionForUserQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(nameof(GetWFTranHistory))]
    public async Task<ActionResult<object>> GetWFTranHistory(string moduleId, string sourceId)
    {
        try
        {
            List<WorkFlowTransactionDTO> wfTranHistory = await _wfTranService.GetWFTranHistoryAsync(
                new WorkFlowTransactionResponse { ModuleId = moduleId, SourceId = sourceId }
            );
            return wfTranHistory;
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost(EndpointRoutes.Action_AddWorkFlow)]
    public async Task<ServiceResponse> AddWorkFlow(AddWorkFlowCommand command)
    {
        return await mediator.Send(command);
    }
}
