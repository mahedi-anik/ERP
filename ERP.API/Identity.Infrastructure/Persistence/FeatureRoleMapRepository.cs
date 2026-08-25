using Application.DataModel.Context;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Infrastructure.Repositories;
using Base.Shared.Constants;
using Identity.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public class FeatureRoleMapRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContext
) : BaseRepository<FeatureRoleMap>(dbContext), IFeatureRoleMapRepository
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<string[]> GetFeatureIdsByRoleIds(string[] roleIds)
    {
        string[] featureIds;

        if (roleIds.Any(x => x == BuiltInRoles.SuperAdmin))
        {
            featureIds = await _dbContext.AppFeatures.Select(x => x.Id).ToArrayAsync();
        }
        else
        {
            var featureRoleMaps = await FilterAsync(f => roleIds.Any(y => y == f.RoleId));
            featureIds = featureRoleMaps.Select(o => o.FeatureId).Distinct().ToArray();
        }

        return featureIds;
    }

    #endregion
}
