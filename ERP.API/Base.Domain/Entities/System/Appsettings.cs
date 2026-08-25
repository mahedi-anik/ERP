namespace Base.Domain.Entities.System;

public class AppSettings
{
    public string BaseFileDrive { get; set; }
    public string Site { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string Secret { get; set; }
    public int AccessTokenLifetimeInMinute { get; set; }
    public int RefreshTokenLifetimeInMinute { get; set; }
}
