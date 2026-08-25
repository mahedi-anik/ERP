namespace Identity.Application.DTOs.Responses;

public class AuthenticationResponse
{
    //public UserResponse User { get; set; }

    public string AccessToken { get; set; } = string.Empty;

    public DateTime ExpiresOn { get; set; }

    public string RefreshToken { get; set; } = string.Empty;
}
