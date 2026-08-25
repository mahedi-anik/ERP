using Base.Application.Extensions;

namespace Identity.Application.Utilities;

public static class PasswordUtility
{
    public static bool BeStrongPassword(string newPassword)
    {
        if (
            newPassword.IsNullOrBlank()
            || newPassword.Length < 8
            || newPassword.Length > 32
            || !newPassword.Any(char.IsUpper)
            || !newPassword.Any(char.IsLower)
            || newPassword.Contains(' ')
        )
        {
            return false;
        }

        var specialCh = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
        var specialChArray = specialCh.ToCharArray();
        var passArray = newPassword.ToCharArray();

        if (!passArray.Any(x => specialChArray.Contains(x)))
        {
            return false;
        }

        return true;
    }
}
