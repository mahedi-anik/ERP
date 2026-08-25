using Base.Domain.Entities.Identity;

namespace Base.Application.Providers.Interfaces;

public interface IAuthenticationContextProvider
{
    AuthenticationContext GetAuthenticationContext();
}
