using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class AuthToken : EntityBase
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime ExpiresOn { get; set; }

    public string RefreshToken { get; set; } = string.Empty;
}
