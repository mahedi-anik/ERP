using Accounting.Application.Commands.Vouchers;
using Accounting.Application.Queries.Vouchers;
using Base.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Presentation.Controllers;

[ApiController]
[Route("api/voucher")]
public class VoucherController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateVoucherCommand command)
    {
        var id = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var voucher = await _mediator.Send(new GetVoucherQuery(id));
        return voucher != null ? Ok(voucher) : NotFound();
    }

    [HttpGet("type/{type}")]
    public async Task<IActionResult> GetByType(VoucherType type)
    {
        var vouchers = await _mediator.Send(new GetVouchersByTypeQuery(type));
        return Ok(vouchers);
    }
}
