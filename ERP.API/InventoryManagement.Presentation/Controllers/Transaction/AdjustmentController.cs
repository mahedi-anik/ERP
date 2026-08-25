using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.Transaction;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class AdjustmentController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetAdjustment)]
    public async Task<QueryRecordResponse<AdjustmentResponse>> GetAdjustment(
        [FromQuery] GetAdjustmentQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetAdjustments)]
    public async Task<QueryRecordsResponse<AdjustmentResponse>> GetAdjustments(
        [FromQuery] GetAdjustmentsQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetAdjustmentsByMember)]
    public async Task<QueryRecordsResponse<AdjustmentResponse>> GetAdjustmentsByMember(
        [FromQuery] GetAdjustmentsByMemberQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetAdjustmentsTotal)]
    public async Task<QueryRecordResponse<AdjustmentResponse>> GetAdjustmentsTotal(
        [FromQuery] GetAdjustmentsTotalQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_AddAdjustment)]
    public async Task<ServiceResponse> AddAdjustment(AddAdjustmentCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateAdjustment)]
    public async Task<ServiceResponse> UpdateAdjustment(UpdateAdjustmentCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteAdjustment)]
    public async Task<ServiceResponse> DeleteAdjustment([FromQuery] DeleteAdjustmentCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
