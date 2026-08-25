using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Users;

public class UpdateLoggedInUserPasswordCommand : IRequest<ServiceResponse>
{
    public string OldPassword { get; set; } = string.Empty;

    public string NewPassword { get; set; } = string.Empty;

    public string ConfirmPassword { get; set; } = string.Empty;
}
