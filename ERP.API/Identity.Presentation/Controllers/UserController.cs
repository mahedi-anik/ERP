using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using Identity.Application.Commands.Authentication;
using Identity.Application.Commands.Users;
using Identity.Application.DTOs.Responses;
using Identity.Application.Queries.Users;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Presentation.Controllers;

[ApiController]
[AuthorizationNotRequiredAttribute]
//[ControllerName("Identity.Command")]
[Route("api/[controller]")]
public class UserController(IMediator mediator, IHttpContextAccessor httpContextAccessor)
    : ControllerBase
{
    #region Ctor

    #endregion

    #region Query

    [HttpGet(EndpointRoutes.Action_GetUser)]
    public async Task<QueryRecordResponse<UserResponse>> GetUser([FromQuery] GetUserQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetUsers)]
    public async Task<QueryRecordsResponse<UserResponse>> GetUsers([FromQuery] GetUsersQuery query)
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetLoggedInUser)]
    public async Task<QueryRecordResponse<LoggedInUserResponse>> GetLoggedInUser(
        [FromQuery] GetLoggedInUserQuery query
    )
    {
        return await mediator.Send(query);
    }

    #endregion

    #region Command

    #region Token

    [AuthorizationNotRequired]
    [HttpPost(EndpointRoutes.Action_AuthenticateToken)]
    public async Task<ServiceResponse> AuthenticateToken()
    {
        var httpContext = httpContextAccessor.HttpContext;

        if (httpContext is null)
            return new ServiceResponse().BuildBadRequestResponse("Bad request");

        var command = new AuthenticateCommand()
        {
            UserName = httpContext.Request.Form["UserName"].ToString(),
            Password = httpContext.Request.Form["Password"].ToString(),
        };

        return await mediator.Send(command);
    }

    [AuthorizationNotRequired]
    [HttpPost(EndpointRoutes.Action_ValidateToken)]
    public async Task<ServiceResponse> ValidateToken(ValidateTokenCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion

    #region User

    [HttpPost(EndpointRoutes.Action_AddUser)]
    public async Task<ServiceResponse> AddUser(AddUserCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateUser)]
    public async Task<ServiceResponse> UpdateUser(UpdateUserCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateLoggedInUser)]
    public async Task<ServiceResponse> UpdateLoggedInUser(UpdateLoggedInUserCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateLoggInUserPassword)]
    public async Task<ServiceResponse> UpdateLoggedInUserPassword(
        UpdateLoggedInUserPasswordCommand command
    )
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateUserPassword)]
    public async Task<ServiceResponse> UpdateUserPassword(UpdateUserPasswordCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateUserRoles)]
    public async Task<ServiceResponse> UpdateUserRoles(UpdateUserRolesCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_ResetUserPassword)]
    public async Task<ServiceResponse> ResetUserPassword(ResetUserPasswordCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateUserStatus)]
    public async Task<ServiceResponse> UpdateUserStatus(UpdateUserStatusCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpDelete(EndpointRoutes.Action_DeleteUser)]
    public async Task<ServiceResponse> DeleteUser([FromQuery] DeleteUserCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion

    #region AccountActivationRequest

    [HttpPost(EndpointRoutes.Action_SendUserAccountActivationRequest)]
    public async Task<ServiceResponse> SendUserAccountActivationRequest(
        SendUserAccountActivationRequestCommand command
    )
    {
        return await mediator.Send(command);
    }

    [HttpPost(EndpointRoutes.Action_VerifyUserAccountActivationRequest)]
    public async Task<ServiceResponse> VerifyUserAccountActivationRequest(
        VerifyUserAccountActivationRequestCommand command
    )
    {
        return await mediator.Send(command);
    }

    #endregion

    #endregion
}
