using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace Base.Presentation.Handlers;

public class AuthorizedHandler(IHttpContextAccessor httpContextAccessor) : AuthorizationHandler<AuthorizedRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AuthorizedRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            // Your database permission check logic using EF Core can be performed here
            // For demonstration purpose, let's consider the user is authorized
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}