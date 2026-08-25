using Application.DataModel.Context;
using Base.Domain.Entities.Identity;
using Base.Infrastructure.Repositories;
using Identity.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public class AppModuleRepository(ApplicationDbContext dbContext)
    : BaseRepository<AppModule>(dbContext),
        IAppModuleRepository
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<List<AppModule>> GetAvailableModulesWithFeatures()
    {
        return await _dbSet
            .Include(i => i.ModuleFeatures)
            .ThenInclude(i => i.Feature)
            .ToListAsync();
    }

    /*
    public async Task<bool> BeAnExistingAppModule(string claim)
    {
        var filter = Builders<AppModule>.Filter.Where(x => x.Name.ToLower() == claim.ToLower());

        return await _mongoDbContextProvider.Exists(filter);
    }

    public async Task<RoleClaimMap[]> GetClaimsForRoleIds(string[] roleIds)
    {
        var filter = Builders<RoleClaimMap>.Filter.In(x => x.RoleId, roleIds);

        var results = await _mongoDbContextProvider.GetDocuments(filter: filter);

        return results is not null ? results.ToArray() : Array.Empty<RoleClaimMap>();
    }

    public async Task<AppModule> AddAppModule(AppModule AppModule)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();

        await _mongoDbContextProvider.InsertDocument(AppModule);

        return AppModule;
    }

    public async Task<AppModule[]> GetClaimsForClaimNames(string[] claimNames)
    {
        var filter = Builders<AppModule>.Filter.In(x => x.Name, claimNames);

        var results = await _mongoDbContextProvider.GetDocuments(filter: filter);

        return results is not null ? results.ToArray() : Array.Empty<AppModule>();
    }

    public async Task<(long Count, AppModule[] AppModules)> GetClaims()
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();

        var filter = Builders<AppModule>.Filter.Empty;

        var count = await _mongoDbContextProvider.CountDocuments(filter: filter);

        var claims = await _mongoDbContextProvider.GetDocuments(filter: filter);

        return (count, claims is not null ? claims.ToArray() : Array.Empty<AppModule>());
    }

    public async Task<AppModule[]> GetUserClaims(int userId)
    {
        // find user roles, then from roles, find claims, then from claims assign in token

        var roles = await _roleRepository.GetUserRoles(userId);

        var roleIds = roles.Select(r => r.RoleId).Distinct().ToArray();

        var roleClaimMaps = await GetClaimsForRoleIds(roleIds);

        var claims = await GetClaimsForClaimNames(roleClaimMaps.Select(x => x.AppModule).Distinct().ToArray());

        return claims;
    }
    */
    #endregion
}
