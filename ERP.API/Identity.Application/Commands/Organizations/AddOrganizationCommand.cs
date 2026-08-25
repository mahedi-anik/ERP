using Base.Application.DTOs;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.Organizations;

/// <summary>
/// Adds a new organization which acts as the tenant for organizational data. i.e. Interests, Users, Roles etc.
/// </summary>
public class AddOrganizationCommand : IRequest<ServiceResponse>
{
    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTime EffectiveDate { get; set; }

    public FileUploadRequest? Avatar { get; set; }

    public string[] Features { get; set; } = [];
}
