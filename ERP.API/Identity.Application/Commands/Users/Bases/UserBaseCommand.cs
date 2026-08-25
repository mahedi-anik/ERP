namespace Identity.Application.Commands.Users.Bases;

public class UserBaseCommand
{
    public string UserName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string DisplayName
    {
        get
        {
            var displayname = FirstName;
            if (!string.IsNullOrEmpty(LastName))
            {
                displayname += $" {LastName}";
            }
            return displayname;
        }
    }

    public string Email { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;
}
