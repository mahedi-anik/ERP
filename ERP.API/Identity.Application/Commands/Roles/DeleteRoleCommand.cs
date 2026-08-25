using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Roles;

public class DeleteRoleCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
}
