using Base.Application.DTOs.Requests;
using Identity.Application.DTOs.Responses;

namespace Identity.Application.Queries.Organizations;

/// <summary>
/// Returns a list of organizations.
/// </summary>
public class GetOrganizationsUsageStatisticsQuery
    : GenericDetailsPaginatedQueryBase<OrganizationUsageStatisticsResponse>
{
    /// <summary>
    /// Send multiple organization ids in an array.
    /// </summary>
    public string[] OrganizationIds { get; set; } = [];
}
