using Base.Application.DTOs.Requests;
using Identity.Application.DTOs.Responses;

namespace Identity.Application.Queries.OrganizationScheduleGenerationRules;

/// <summary>
/// Returns a list of organizations payment rule lists.
/// </summary>
public class GetOrganizationScheduleGenerationRulesQuery
    : GenericDetailsPaginatedQueryBase<ScheduleGenerationRuleResponse>
{
    public string OrganizationId { get; set; }
}
