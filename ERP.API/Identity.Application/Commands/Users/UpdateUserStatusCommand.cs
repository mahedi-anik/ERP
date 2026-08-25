using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using MediatR;

namespace Identity.Application.Commands.Users;

public class UpdateUserStatusCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }

    public ActiveStatus Status { get; set; } = ActiveStatus.Active;
}
