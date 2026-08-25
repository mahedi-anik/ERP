using System.Data;
using System.Linq.Expressions;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using Base.Shared.Constants;
using Identity.Application.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Services;

public class UserDomainService(
    UserManager<AppUser> userManager,
    IGenericRepository genericRepository,
    IOrganizationalContextDataFilterService organizationalContextDataFilterService
) : IUserDomainService
{
    public async Task<AppUser> CreateUser(AppUser user, string password, string[] roles)
    {
        roles = AssignBuiltInRoles(user: user, roles: roles);

        // Create user in DB first
        var createResult = await userManager.CreateAsync(user);
        if (!createResult.Succeeded)
        {
            throw new DataException(
                string.Join(Environment.NewLine, createResult.Errors.Select(e => e.Description))
            );
        }

        // Now set the password
        var passwordResult = await userManager.AddPasswordAsync(user, password);
        if (!passwordResult.Succeeded)
        {
            throw new DataException(
                string.Join(Environment.NewLine, passwordResult.Errors.Select(e => e.Description))
            );
        }

        await UpdateUserRoles(user, roles);

        await UpdateUserEntityMap(
            userId: user.Id,
            memberId: "", // user.MemberId,
            organizationId: user.OrganizationId
        );

        await genericRepository.SaveChangesAsync();

        return user;
    }

    private static string[] AssignBuiltInRoles(AppUser user, string[] roles)
    {
        //if (user.UserType == UserTypeEnum.Admin)
        //{
        //    roles = [.. roles, BuiltInRoles.TenantAdmin];
        //}
        //else if (user.UserType == UserTypeEnum.SuperAdmin)
        //{
        //    roles = [.. roles, BuiltInRoles.SuperAdmin];
        //}

        return roles;
    }

    public async Task<AppUser> UpdateUser(AppUser user, string[] roles)
    {
        roles = AssignBuiltInRoles(user: user, roles: roles);

        await genericRepository.UpdateAsync(user);

        if (roles is not null && roles.Length != 0)
            await UpdateUserRoles(user, roles);

        return user;
    }

    private async Task UpdateUserRoles(AppUser user, string[] roleNames)
    {
        //Remove existing roles.
        var (_, userRoleMaps) = await genericRepository.FindAllAsync<UserRoleMap>(x =>
            x.UserId == user.Id
        );

        if (userRoleMaps.Count > 0)
            genericRepository.RemoveRange(userRoleMaps);

        var userRoles = new List<UserRoleMap>();

        // if roles were sent map user to role
        if (roleNames != null && roleNames.Length != 0)
        {
            Expression<Func<AppRole, bool>> dataFilters = x => roleNames.Contains(x.Name);

            dataFilters =
                await organizationalContextDataFilterService.AddOrganizationalContextDataFilter(
                    dataFilters,
                    user.OrganizationId
                );

            // Include built-in roles
            dataFilters = dataFilters.Or(x =>
                roleNames.Contains(x.Name) && BuiltInRoles.AllRoles.Contains(x.Id)
            );

            var (_, roles) = await genericRepository.FindAllAsync(dataFilters);

            foreach (var role in roles)
            {
                var roleMap = new UserRoleMap() { UserId = user.Id, RoleId = role.Id };
                userRoles.Add(roleMap);
            }
        }

        if (userRoles.Count != 0)
            await genericRepository.InsertRangeAsync(userRoles);
    }

    public async Task UpdateUserEntityMap(string userId, string? memberId, string organizationId)
    {
        ////Remove existing EntitySubscriptionSetting for Member.
        //await genericRepository.DeleteAsync<EntitySubscriptionSetting>(x =>
        //    x.SubscriberId == userId
        //    && x.SubscriberType == SubscriberType.USER
        //    && x.EntityType == EntityTypeEnum.Member
        //);

        //Remove existing EntitySubscriptionSetting for Organization.
        await genericRepository.DeleteAsync<EntitySubscriptionSetting>(x =>
            x.SubscriberId == userId
            && x.SubscriberType == SubscriberType.USER
            && x.EntityType == EntityTypeEnum.Organization
        );

        //if (!memberId.IsNullOrBlank())
        //{
        //    var userMemberEntityMap = new EntitySubscriptionSetting()
        //    {
        //        SubscriberId = userId,
        //        SubscriberType = SubscriberType.USER,
        //        EntityId = memberId,
        //        EntityType = EntityTypeEnum.Member,
        //    };

        //    genericRepository.Add(userMemberEntityMap);
        //}

        var userOrganizationEntityMap = new EntitySubscriptionSetting()
        {
            SubscriberId = userId,
            SubscriberType = SubscriberType.USER,
            EntityId = organizationId,
            EntityType = EntityTypeEnum.Organization,
        };

        await genericRepository.InsertAsync(userOrganizationEntityMap);
    }
}
