using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Microsoft.AspNetCore.Http;

namespace Base.Application.Providers;

public class AuthenticationContextProvider(IHttpContextAccessor httpContextAccessor)
    : IAuthenticationContextProvider
{
    public AuthenticationContext GetAuthenticationContext()
    {
        var httpContext = httpContextAccessor.HttpContext;

        if (httpContext is not null)
        {
            var requestUri = (string?)httpContext.Items["RequestUri"];
            var user = (AppUser?)httpContext.Items["User"];
            var accessToken = (string?)httpContext.Items["AccessToken"];

            return new AuthenticationContext(
                requestUri ?? "",
                user ?? new AppUser(),
                accessToken ?? ""
            );
        }
        else
            return new AuthenticationContext();
    }
}
