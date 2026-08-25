using Accounting.Application.Commands.Vouchers.CR;
using Accounting.Application.DTOs.Responses;
using Accounting.Application.Queries.CR;
using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class CRController(IMediator mediator)
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetCRVoucherById)]
    public async Task<QueryRecordResponse<VoucherResponse>> GetCRVoucherById(
        [FromQuery] GetCRQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetCRVouchersByVoucerNo)]
    public async Task<QueryRecordResponse<VoucherResponse>> GetCRVouchersByVoucerNo(
        [FromQuery] GetCRQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetCRVouchers)]
    public async Task<QueryRecordsResponse<VoucherResponse>> GetCRVouchers(
        [FromQuery] GetCRsQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_AddCRVouchers)]
    public async Task<ServiceResponse> AddCRVouchers(AddCRVoucherCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPost(EndpointRoutes.Action_UpdateCRVouchers)]
    public async Task<ServiceResponse> UpdateCRVouchers(UpdateCRVoucherCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteCRVouchers)]
    public async Task<ServiceResponse> DeleteCRVoucher([FromQuery] DeleteCRVoucherCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
