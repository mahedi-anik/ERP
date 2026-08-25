using Base.Application.Extensions;
using Base.Domain.Entities.Identity;

namespace Identity.Application.DTOs.Responses;

public class OrganizationForElevatedAccessResponse
{
    public OrganizationForElevatedAccessResponse(Organization organization)
    {
        ClassExtensions.MapProperties(organization, this);
    }

    public string Name { get; set; } = string.Empty;

    public string Avatar { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
}
