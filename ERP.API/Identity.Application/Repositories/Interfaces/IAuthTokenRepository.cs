using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;

namespace Identity.Application.Repositories.Interfaces;

public interface IAuthTokenRepository : IBaseRepository<RefreshToken>
{
    Task<AppUser> Authenticate(string userName, string password);

    Task<bool> BeAnExistingRefreshToken(string refreshToken);

    Task<AuthToken> ValidateToken(string jwt);

    Task<AuthToken> GenerateAuthToken(AppUser user);
}
