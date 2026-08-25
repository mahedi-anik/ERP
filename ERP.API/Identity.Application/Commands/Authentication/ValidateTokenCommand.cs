using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Authentication;

public class ValidateTokenCommand : IRequest<ServiceResponse>
{
    public string RefreshToken { get; set; } = string.Empty;
}
