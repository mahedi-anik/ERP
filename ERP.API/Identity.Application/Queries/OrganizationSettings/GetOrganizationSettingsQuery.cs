using Base.Application.DTOs.Requests;
using Identity.Application.DTOs.Responses;

namespace Identity.Application.Queries.OrganizationSettings;

/// <summary>
/// Returns a list of organizations settings lists.
/// </summary>
public class GetOrganizationSettingsQuery
    : GenericDetailsPaginatedQueryBase<OrganizationSettingResponse>
{
    public string OrganizationId { get; set; }
}
