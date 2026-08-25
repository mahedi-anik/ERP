using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Users;

public class UpdateUserRolesCommand : IRequest<ServiceResponse>
{
    public string UserId { get; set; }

    public string[] RoleNames { get; set; } = Array.Empty<string>();
}
