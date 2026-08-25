using Base.Application.DTOs.Responses;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.OrganizationScheduleGenerationRules;

public class GetOrganizationScheduleGenerationRuleQuery
    : IRequest<QueryRecordResponse<ScheduleGenerationRuleResponse>>
{
    public string Id { get; set; } = string.Empty;
}
