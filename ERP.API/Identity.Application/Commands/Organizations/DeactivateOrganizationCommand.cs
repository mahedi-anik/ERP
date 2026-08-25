namespace Identity.Application.Commands.Organizations;

/// <summary>
/// Deactivates an Organization which in turn reactivates all organizational data. i.e. Interests, Users, Roles etc.
/// </summary>
public class DeactivateOrganizationCommand : DeleteOrganizationCommand
{

}