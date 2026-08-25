using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Authentication;

public class AuthenticateCommand : IRequest<ServiceResponse>
{
    public string UserName { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
