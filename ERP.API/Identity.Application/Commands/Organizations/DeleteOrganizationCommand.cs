using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Organizations;

/// <summary>
/// Deletes an Organization which also deletes all organizational data. i.e. Interests, Users, Roles etc.
/// </summary>
public class DeleteOrganizationCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}