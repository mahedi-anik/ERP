namespace Base.Shared.Constants;

public static class CommonConstants
{
    public static string[] Client_Origins = new string[]
    {
        "https://localhost:4200",
        "https://localhost:4200",
    };

    public static string[] AllowedSwaggerEnvironments = new[] { "Development", "dev-az" };

    public static string Consumer_Tag = "consumer";
    public static string Provider_Tag = "provider";

    public static string DEFAULT_PASSWORD = "User@1234";

    public static string[] OnboardUserMetaTags = new[] { Consumer_Tag, Provider_Tag };

    public static string QueryParam_All = "All";
}
