using Accounting.Application.Commands.AccountsHeadTypes;
using Accounting.Application.DTOs.Responses;
using Accounting.Application.Queries.AccountsHeadTypes;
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
public class AccountsHeadTypeController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Fields

    private readonly IMediator _mediator = mediator;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    #endregion
    #region Ctor

    #endregion

    #region Methods

    [HttpGet(EndpointRoutes.Action_GetAccountsHeadType)]
    public async Task<QueryRecordResponse<AccountHeadTypesResponse>> GetAccountsHeadType(
        [FromQuery] GetAccountsHeadTypeQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetAccountsHeadTypes)]
    public async Task<QueryRecordsResponse<AccountHeadTypesResponse>> GetAccountsHeadTypes(
        [FromQuery] GetAccountsHeadTypesQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateAccountsHeadType)]
    public async Task<ServiceResponse> CreateAccountsHeadType(
        CreateAccountsHeadTypesCommand command
    )
    {
        return await _mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateAccountsHeadType)]
    public async Task<ServiceResponse> UpdateAccountsHeadType(UpdateAccountsHeadTypeCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteAccountsHeadType)]
    public async Task<ServiceResponse> DeleteAccountsHeadType([FromQuery] DeleteAccountsHeadTypeCommand command)
    {
        return await _mediator.Send(command);
    }

    #endregion
}
