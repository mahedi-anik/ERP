using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Features;

public class AddFeatureRoleMapsCommand : IRequest<ServiceResponse>
{
    public string RoleId { get; set; } = string.Empty;

    public string[] Features { get; set; } = Array.Empty<string>();
}
