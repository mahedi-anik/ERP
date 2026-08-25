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
public class DepositController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetDeposit)]
    public async Task<QueryRecordResponse<DepositResponse>> GetDeposit(
        [FromQuery] GetDepositQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetDeposits)]
    public async Task<QueryRecordsResponse<DepositResponse>> GetDeposits(
        [FromQuery] GetDepositsQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetDepositsByMember)]
    public async Task<QueryRecordsResponse<DepositResponse>> GetDepositsByMember(
        [FromQuery] GetDepositsByMemberQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetDepositsTotal)]
    public async Task<QueryRecordResponse<DepositResponse>> GetDepositsTotal(
        [FromQuery] GetDepositsTotalQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_AddDeposit)]
    public async Task<ServiceResponse> AddDeposit(AddDepositCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateDeposit)]
    public async Task<ServiceResponse> UpdateDeposit(UpdateDepositCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteDeposit)]
    public async Task<ServiceResponse> DeleteDeposit([FromQuery] DeleteDepositCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
