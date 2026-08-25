using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

/// <summary>
/// Deletes an Organization schedule generation rule.
/// </summary>
public class DeleteOrganizationScheduleGenerationRuleCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}