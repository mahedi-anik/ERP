using Base.Application.DTOs.Responses;

namespace Identity.Application.DTOs.Responses;

public class LoggedInUserResponse
{
    public LoggedInUserResponse() { }

    public LoggedInUserResponse(UserResponse user, ModuleResponse[] userModules)
    {
        User = user;
        UserModules = userModules;
    }

    public UserResponse User { get; set; } = new();

    public ModuleResponse[] UserModules { get; set; }
}
