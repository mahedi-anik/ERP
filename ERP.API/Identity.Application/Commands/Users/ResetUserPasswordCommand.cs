using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Users;

public class ResetUserPasswordCommand : IRequest<ServiceResponse>
{
    public string UserId { get; set; }

    public string Password { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}
