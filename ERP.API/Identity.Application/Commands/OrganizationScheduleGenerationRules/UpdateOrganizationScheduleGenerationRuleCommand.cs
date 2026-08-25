namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

/// <summary>
/// Updates an Organization schedule generation rule.
/// </summary>
public class UpdateOrganizationScheduleGenerationRuleCommand : AddOrganizationScheduleGenerationRuleCommand
{
    public string Id { get; set; } = string.Empty;
}