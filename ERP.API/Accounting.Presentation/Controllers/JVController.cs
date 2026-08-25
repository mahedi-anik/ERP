using Accounting.Application.Commands.JV;
using Accounting.Application.DTOs.Requests;
using Accounting.Application.Queries.JV;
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
public class JVController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
{
    #region Fields

    private readonly IMediator _mediator = mediator;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    #endregion
    #region Ctor
    #endregion

    #region Methods
    [HttpGet(EndpointRoutes.Action_GetJVVouchers)]
    public async Task<QueryRecordsResponse<TransactionRequest>> GetJVVouchers(
        [FromQuery] GetJVsQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetJVVouchersByVoucerNo)]
    public async Task<QueryRecordsResponse<TransactionRequest>> GetJVVouchersByVoucerNo(
        [FromQuery] GetJVQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateJVVouchers)]
    public async Task<ServiceResponse> CreateJVVouchers(JVCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteJVVouchers)]
    public async Task<ServiceResponse> DeleteJVVouchers([FromQuery] DeleteJVVoucherCommand command)
    {
        return await _mediator.Send(command);
    }

    #endregion
}
