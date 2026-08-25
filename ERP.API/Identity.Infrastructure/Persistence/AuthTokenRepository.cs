using Application.DataModel.Context;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.System;
using Base.Infrastructure.Repositories;
using Base.Shared;
using Identity.Application.Repositories.Interfaces;
using Identity.Application.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Identity.Infrastructure.Persistence;

public class AuthTokenRepository(
    ApplicationDbContext dbContext,
    IUserRepository userRepository,
    IConfiguration configuration,
    //IRoleRepository roleRepository,
    //IClaimPermissionRepository claimPermissionRepository,
    ITokenGeneratorService jwtService,
    IOptions<AppSettings> appSettings
) : BaseRepository<RefreshToken>(dbContext), IAuthTokenRepository
{
    #region Fields
    private readonly AppSettings _appSettings = appSettings.Value;

    #endregion
    #region Ctor

    #endregion

    #region Methods

    public async Task<AppUser?> Authenticate(string userName, string password)
    {
        var user = await userRepository.AuthenticateUserAsync(userName, password);

        return user;
    }

    public async Task<bool> BeAnExistingRefreshToken(string refreshToken)
    {
        return await ExistAsync(x => x.Jwt == refreshToken);
    }

    public async Task<AuthToken> ValidateToken(string token)
    {
        AuthToken result = null;

        var validationResult = jwtService.ValidateJwtToken(token);

        var refreshToken = await FindAsync(x => x.Jwt == token);

        if (refreshToken is not null)
        {
            var user = await userRepository.FindAsync(refreshToken.UserId);

            // delete the old refresh token
            await DeleteByIdAsync(refreshToken.Id);

            if (!validationResult.isValid)
            {
                //if (user == null)
                //    return ServiceResponse.BuildErrorResponse("User not found.");
                throw new HandledException("Token invalid");
            }

            result = await GenerateAuthToken(user: user);
        }
        return result;
    }

    public async Task<AuthToken> GenerateAuthToken(AppUser user)
    {
        var userId = user.Id;

        var lifeTime = DateTime.UtcNow.AddMinutes(_appSettings.AccessTokenLifetimeInMinute);

        //ClaimPermission[] userClaims = await _claimPermissionRepository.GetUserClaims(userId);

        //string jwtToken = _jwtService.GenerateJwtToken(userId: userId, userClaims: userClaims.Select(x => x.Name).ToArray());

        string jwtToken = jwtService.GenerateJwtToken(
            userId: userId,
            claims: Array.Empty<string>(),
            false
        );

        // delete old refresh tokens
        await DeleteAsync(x => x.UserId == userId);

        // create refresh token
        RefreshToken refreshToken = new() { UserId = user.Id };
        // save the refresh token
        await InsertAsync(refreshToken);

        refreshToken.Jwt = jwtService.GenerateJwtToken(
            userId: userId,
            claims: new[] { refreshToken.Id.ToString() },
            true
        );
        await UpdateAsync(refreshToken);

        // return the auth token with refresh token
        var result = new AuthToken()
        {
            AccessToken = jwtToken,
            ExpiresOn = lifeTime,
            RefreshToken = refreshToken.Jwt,
        };

        return result;
    }

    #endregion
}
