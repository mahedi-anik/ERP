using Accounting.Application.Commands.AccountsSubHeadTypes;
using Accounting.Application.DTOs.Responses;
using Accounting.Application.Queries.AccountsSubHeadTypes;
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
public class AccountsSubHeadTypeController(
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

    [HttpGet(EndpointRoutes.Action_GetAccountsSubHeadType)]
    public async Task<QueryRecordResponse<AccountSubHeadTypesResponse>> GetAccountsSubHeadType(
        [FromQuery] GetAccountsSubHeadTypeQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetAccountSubHeadTypesByAccountsHead)]
    public async Task<
        QueryRecordsResponse<AccountSubHeadTypesResponse>
    > GetAccountSubHeadTypesByAccountsHead(
        [FromQuery] GetAccountSubHeadTypesByAccountsHeadQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetAccountsSubHeadTypes)]
    public async Task<QueryRecordsResponse<AccountSubHeadTypesResponse>> GetAccountsSubHeadTypes(
        [FromQuery] GetAccountsSubHeadTypesQuery query
    )
    {
        return await _mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateAccountsSubHeadType)]
    public async Task<ServiceResponse> CreateAccountsSubHeadType(
        CreateAccountsSubHeadTypesCommand command
    )
    {
        return await _mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateAccountsSubHeadType)]
    public async Task<ServiceResponse> UpdateAccountsSubHeadType(
        UpdateAccountsSubHeadTypeCommand command
    )
    {
        return await _mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteAccountsSubHeadType)]
    public async Task<ServiceResponse> DeleteAccountsSubHeadType(
        [FromQuery] DeleteAccountsSubHeadTypeCommand command
    )
    {
        return await _mediator.Send(command);
    }

    #endregion
}
