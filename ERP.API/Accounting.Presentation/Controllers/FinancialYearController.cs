using Accounting.Application.Commands.FinancialYear;
using Accounting.Application.DTOs.Responses;
using Accounting.Application.Queries.FinancialYear;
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
public class FinancialYearController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
{
    #region Fields

    private readonly IMediator _mediator = mediator;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    #endregion
    #region Ctor
    #endregion

    #region Methods
    [HttpGet(EndpointRoutes.Action_GetFinancialYear)]
    public async Task<QueryRecordResponse<FinancialYearResponse>> GetFinancialYear(
        [FromQuery] GetFinancialYearQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetFinancialYears)]
    public async Task<QueryRecordsResponse<FinancialYearResponse>> GetFinancialYears(
        [FromQuery] GetFinancialYearsQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateFinancialYear)]
    public async Task<ServiceResponse> CreateFeesItem(CreateFinancialYearCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateFinancialYear)]
    public async Task<ServiceResponse> UpdateFinancialYear(UpdateFinancialYearCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteFinancialYear)]
    public async Task<ServiceResponse> DeleteFinancialYear([FromQuery] DeleteFinancialYearCommand command)
    {
        return await _mediator.Send(command);
    }
    #endregion
}
