using System.Data;
using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Infrastructure.Repositories;
using Identity.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public class RoleRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContext,
    IFeatureRoleMapRepository featureRoleMapRepository,
    IUserRoleMapRepository userRoleMapRepository,
    IAppFeatureRepository appFeatureRepository
) : BaseRepository<AppRole>(dbContext), IRoleRepository
{
    #region Methods

    public async Task<AppRole> AddRole(AppRole role, string[] features)
    {
        await InsertAsync(role);

        await AddFeatureRoleMaps(role, features);

        return role;
    }

    public async Task AddFeatureRoleMaps(AppRole role, string[] features)
    {
        var featureRoleMaps = new List<FeatureRoleMap>();

        foreach (var feature in features.Distinct())
        {
            var featureRoleMap = new FeatureRoleMap()
            {
                RoleId = role.Id,
                Role = role,
                FeatureId = feature,
            };

            featureRoleMaps.Add(featureRoleMap);
        }

        await featureRoleMapRepository.InsertRangeAsync(featureRoleMaps);
    }

    public async Task<AppRole> UpdateRole(string roleId, string[] features)
    {
        var role = await FindAsync(roleId) ?? throw new DataException("No role exist.");

        // remove existing role claim maps
        await featureRoleMapRepository.DeleteAsync(x => x.RoleId == roleId);

        // add new ones.
        await AddFeatureRoleMaps(role, features);

        return role;
    }

    public async Task<bool> BeAnExistingRole(string role)
    {
        return await ExistAsync(x => x.Name == role);
    }

    //public async Task<bool> BeAnExistingRoleById(int roleId)
    //{
    //    return await ExistAsync(x => x.Id == roleId);
    //}

    public async Task<AppRole[]> GetRolesByNames(string[] names, string organizationId)
    {
        Expression<Func<AppRole, bool>> filter = x =>
            x.OrganizationId == organizationId && names.Contains(x.Name);

        var results = await FilterAsync(predicate: filter);

        return results is not null ? [.. results] : [];
    }

    public async Task<UserRoleMap[]> GetUserRoles(string userId)
    {
        var results = await userRoleMapRepository.FilterAsync(x => x.UserId == userId);

        return results is not null ? [.. results] : [];
    }

    public async Task<(long Count, AppRole[] Roles)> GetRoles(
        string searchTerm,
        int pageIndex,
        int pageSize
    )
    {
        Expression<Func<AppRole, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.Name.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var roles = await FilterAsync(filter, pageIndex, pageSize);

        return (count, roles is not null ? roles.ToArray() : Array.Empty<AppRole>());
    }

    public async Task<(long Count, AppRole[] Roles)> GetRolesByUserId(string userId)
    {
        var roles = await _dbSet
            .Join(
                _dbContext.UserRoles.Where(o => o.UserId == userId),
                x => x.Id,
                y => y.RoleId,
                (x, y) => x
            )
            .ToListAsync();

        return (roles.Count(), roles is not null ? roles.ToArray() : Array.Empty<AppRole>());
    }

    #endregion
}
