namespace Base.Domain.Entities.Identity;

public class AuthenticationContext
{
    public string RequestUri { get; set; }

    public string AccessToken { get; set; }

    public AppUser User { get; set; } //UserBase

    //public string TenantId { get; set; }

    public AuthenticationContext() { }

    public AuthenticationContext(string rquestUri, AppUser user, string accessToken)
    {
        RequestUri = rquestUri;
        User = user;
        AccessToken = accessToken;
        //TenantId = user.TenantId;
    }
}
