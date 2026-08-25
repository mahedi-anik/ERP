using Accounting.Application.Commands.DR;
using Accounting.Application.DTOs.Requests;
using Accounting.Application.Queries.DR;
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
public class DRController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
{
    #region Fields

    private readonly IMediator _mediator = mediator;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    #endregion
    #region Ctor
    #endregion

    #region Methods
    [HttpGet(EndpointRoutes.Action_GetDRVouchers)]
    public async Task<QueryRecordsResponse<TransactionRequest>> GetDRVouchers(
        [FromQuery] GetDRsQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetDRVouchersByVoucerNo)]
    public async Task<QueryRecordsResponse<TransactionRequest>> GetDRVouchersByVoucerNo(
        [FromQuery] GetDRQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateDRVouchers)]
    public async Task<ServiceResponse> CreateDRVouchers(DRCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteDRVouchers)]
    public async Task<ServiceResponse> DeleteDRVouchers([FromQuery] DeleteDRVoucherCommand command)
    {
        return await _mediator.Send(command);
    }

    #endregion
}
