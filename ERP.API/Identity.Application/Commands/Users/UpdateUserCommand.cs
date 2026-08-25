using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Users;

public class UpdateUserCommand : AddUserCommand, IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}
