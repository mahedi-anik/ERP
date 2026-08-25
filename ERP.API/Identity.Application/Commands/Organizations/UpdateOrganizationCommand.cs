namespace Identity.Application.Commands.Organizations;

/// <summary>
/// Updates an Organization.
/// </summary>
public class UpdateOrganizationCommand : AddOrganizationCommand
{
    public string Id { get; set; } = string.Empty;
}