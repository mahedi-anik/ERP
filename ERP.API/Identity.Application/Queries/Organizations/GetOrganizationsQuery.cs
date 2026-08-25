using Base.Application.DTOs.Requests;
using Identity.Application.DTOs.Responses;

namespace Identity.Application.Queries.Organizations;

/// <summary>
/// Returns a list of organizations.
/// </summary>
public class GetOrganizationsQuery : GenericDetailsPaginatedQueryBase<OrganizationResponse>
{
    public DateTime? ToDate { get; set; }

    public DateTime? FromDate { get; set; }

    public bool? IsActive { get; set; }
}
