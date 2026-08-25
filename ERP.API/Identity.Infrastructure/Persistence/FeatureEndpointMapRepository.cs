using Application.DataModel.Context;
using Base.Domain.Entities.Identity;
using Base.Infrastructure.Repositories;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Infrastructure.Persistence;

public class FeatureEndpointMapRepository(ApplicationDbContext dbContext)
    : BaseRepository<FeatureEndpointMap>(dbContext),
        IFeatureEndpointMapRepository
{

    #region Ctor

    #endregion

    #region Methods

    /*
    public async Task<bool> BeAnExistingFeatureClaim(string claim)
    {
        var filter = Builders<FeatureClaim>.Filter.Where(x => x.Name.ToLower() == claim.ToLower());

        return await _mongoDbContextProvider.Exists(filter);
    }

    public async Task<RoleClaimMap[]> GetClaimsForRoleIds(string[] roleIds)
    {
        var filter = Builders<RoleClaimMap>.Filter.In(x => x.RoleId, roleIds);

        var results = await _mongoDbContextProvider.GetDocuments(filter: filter);

        return results is not null ? results.ToArray() : Array.Empty<RoleClaimMap>();
    }

    public async Task<FeatureClaim> AddFeatureClaim(FeatureClaim FeatureClaim)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();

        await _mongoDbContextProvider.InsertDocument(FeatureClaim);

        return FeatureClaim;
    }

    public async Task<FeatureClaim[]> GetClaimsForClaimNames(string[] claimNames)
    {
        var filter = Builders<FeatureClaim>.Filter.In(x => x.Name, claimNames);

        var results = await _mongoDbContextProvider.GetDocuments(filter: filter);

        return results is not null ? results.ToArray() : Array.Empty<FeatureClaim>();
    }

    public async Task<(long Count, FeatureClaim[] FeatureClaims)> GetClaims()
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();

        var filter = Builders<FeatureClaim>.Filter.Empty;

        var count = await _mongoDbContextProvider.CountDocuments(filter: filter);

        var claims = await _mongoDbContextProvider.GetDocuments(filter: filter);

        return (count, claims is not null ? claims.ToArray() : Array.Empty<FeatureClaim>());
    }

    public async Task<FeatureClaim[]> GetUserClaims(int userId)
    {
        // find user roles, then from roles, find claims, then from claims assign in token

        var roles = await _roleRepository.GetUserRoles(userId);

        var roleIds = roles.Select(r => r.RoleId).Distinct().ToArray();

        var roleClaimMaps = await GetClaimsForRoleIds(roleIds);

        var claims = await GetClaimsForClaimNames(roleClaimMaps.Select(x => x.FeatureClaim).Distinct().ToArray());

        return claims;
    }
    */
    #endregion
}
