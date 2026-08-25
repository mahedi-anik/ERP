using Accounting.Application.Commands.TransactionHead;
using Accounting.Application.DTOs.Responses;
using Accounting.Application.Queries.TransactionHead;
using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class TransactionHeadController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
    : ControllerBase
{
    #region Fields

    private readonly IMediator _mediator = mediator;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    #endregion
    #region Ctor

    #endregion

    #region Methods

    [HttpGet(EndpointRoutes.Action_GetTransactionHead)]
    public async Task<QueryRecordResponse<TransactionHeadResponse>> GetTransactionHead(
        [FromQuery] GetTransactionHeadQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetTransactionHeads)]
    public async Task<QueryRecordsResponse<TransactionHeadResponse>> GetTransactionHeads(
        [FromQuery] GetTransactionHeadsQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateTransactionHead)]
    public async Task<ServiceResponse> CreateTransactionHead(CreateTransactionHeadCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateTransactionHead)]
    public async Task<ServiceResponse> UpdateTransactionHead(UpdateTransactionHeadCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpGet(EndpointRoutes.Action_GetTransactionHeadsByAccountsHeadSubHead)]
    public async Task<
        QueryRecordsResponse<TransactionHeadResponse>
    > GetTransactionHeadsByAccountsHeadSubHead(
        [FromQuery] GetTransactionHeadTypesByAccountsHeadSubHeadQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteTransactionHead)]
    public async Task<ServiceResponse> DeleteTransactionHead(
        [FromQuery] DeleteTransactionHeadCommand command
    )
    {
        return await _mediator.Send(command);
    }

    #endregion
}
