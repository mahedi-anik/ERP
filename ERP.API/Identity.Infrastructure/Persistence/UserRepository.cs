using System.Data;
using System.Linq.Expressions;
using Application.DataModel.Context;
using AutoMapper;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using Base.Infrastructure.Repositories;
using Identity.Application.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Persistence;

public class UserRepository(
    ApplicationDbContext dbcontext,
    UserManager<AppUser> userManager,
    IRoleRepository roleRepository,
    IAuthenticationContextProvider authenticationContext,
    IUserRoleMapRepository userRoleRepository,
    IMapper mapper
) : BaseRepository<AppUser>(dbcontext), IUserRepository
{
    #region Methods

    public async Task<bool> BeValidUserPassword(string userId, string password)
    {
        bool passwordMatch = false;

        AppUser user = await FindAsync(userId);

        if (user != null)
            passwordMatch = await userManager.CheckPasswordAsync(user, password);

        return passwordMatch;
    }

    public async Task<bool> BeValidUserNamePassword(string userName, string password)
    {
        bool passwordMatch = false;
        AppUser? user = await userManager.FindByNameAsync(userName);
        if (user is not null)
        {
            passwordMatch = await userManager.CheckPasswordAsync(user, password);
        }
        return passwordMatch;
    }

    public async Task<AppUser?> AuthenticateUserAsync(string userName, string password)
    {
        bool userFound = false;

        var user = await userManager.FindByNameAsync(userName);

        if (user != null)
            userFound = await userManager.CheckPasswordAsync(user, password);

        return userFound ? user : null;
    }

    //public async Task<User> CreateUser(User user, string password, string[] roles)
    //{
    //    user.PasswordHash = userManager.PasswordHasher.HashPassword(user, password);

    //    await InsertAsync(user);

    //    await UpdateUserRoles(user, roles);

    //    await SaveChangesAsync();

    //    return user;
    //}

    public async Task<AppUser> UpdateUser(AppUser user, string[] roles)
    {
        await UpdateAsync(user);

        if (roles is not null && roles.Length != 0)
            await UpdateUserRoles(user, roles);

        return user;
    }

    public async Task<bool> DeleteUser(string id)
    {
        await DeleteByIdAsync(id);

        return true;
    }

    //public async Task<User> UpdateUserPassword(string userId, string password)
    //{
    //    return await UpdateUserPasswordById(userId: userId, password: password);
    //}

    //public async Task<User> UpdateUserPasswordById(string userId, string password)
    //{
    //    var userEntity = await FindAsync(userId);

    //    userEntity.PasswordHash = userManager.PasswordHasher.HashPassword(userEntity, password); // password.Encrypt();

    //    await UpdateAsync(userEntity);

    //    return userEntity;
    //}

    public async Task<UserRoleMap[]> UpdateUserRoles(string userId, string[] roleNames)
    {
        var user = await FindAsync(userId) ?? throw new DataException("User doesn't exist.");

        return await UpdateUserRoles(user: user, roles: roleNames);
    }

    private async Task<UserRoleMap[]> UpdateUserRoles(AppUser user, string[] roles)
    {
        var existingUserRoles = await userRoleRepository.FilterAsync(x => x.UserId == user.Id);

        if (existingUserRoles is not null && existingUserRoles.Count != 0)
            _dbContext.UserRoles.RemoveRange(existingUserRoles);

        var userRoles = new List<UserRoleMap>();

        // if roles were sent map user to role
        if (roles != null && roles.Length != 0)
        {
            var foundRoles = await roleRepository.GetRolesByNames(
                names: roles,
                organizationId: user.OrganizationId
            );

            foreach (var role in foundRoles)
            {
                var roleMap = new UserRoleMap() { UserId = user.Id, RoleId = role.Id };

                userRoles.Add(roleMap);
            }
        }

        if (userRoles.Count != 0)
            await _dbContext.UserRoles.AddRangeAsync(userRoles);

        await SaveChangesAsync();

        return [.. userRoles];
    }

    public async Task<bool> BeAnExistingUser(string userName)
    {
        return await ExistAsync(x => x.UserName == userName);
    }

    public async Task<bool> BeAnExistingUserEmail(string userEmail)
    {
        return await ExistAsync(x => x.Email == userEmail);
    }

    public async Task<bool> BeAnExistingPhoneNumber(string phoneNumber)
    {
        return await ExistAsync(x => x.PhoneNumber == phoneNumber);
    }

    public async Task<bool> BeActiveUser(string userName)
    {
        return await ExistAsync(x => x.UserName == userName && x.IsActive);
    }

    public async Task<AppUser> GetUserByEmail(string userEmail)
    {
        return await FindAsync(x => x.Email == userEmail);
    }

    public async Task<AppUser> GetUserById(string userId)
    {
        var dbset = _dbSet.AsQueryable();

        // Fetch the user along with their roles
        var user = await dbset
            .Include(i => i.UserRoles)
            .ThenInclude(i => i.Role)
            .Where(x => x.Id == userId)
            .FirstOrDefaultAsync();

        return user;
    }

    //public async Task<User> GetUser(int userId)
    //{
    //    var authCtx = _authenticationContextProvider.GetAuthenticationContext();

    //    var filter = Builders<User>.Filter.Eq(x => x.Id, userId);

    //    var user = await _dbContext.FindOne(filter);

    //    return user;
    //}

    public async Task<(long Count, AppUser[] Users)> GetUsers(
        string searchTerm,
        int pageIndex,
        int pageSize
    )
    {
        //var authCtx = _authenticationContextProvider.GetAuthenticationContext();

        Expression<Func<AppUser, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x =>
                x.FirstName.ToLower().Contains(searchTerm.ToLower())
                && x.LastName.ToLower().Contains(searchTerm.ToLower())
                && x.DisplayName.ToLower().Contains(searchTerm.ToLower())
                && x.Email.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var users = await FilterAsync(filter, pageIndex, pageSize);

        return (count, users is not null ? users.ToArray() : Array.Empty<AppUser>());
    }

    //public async Task<bool> BeAnExistingUser(int userId)
    //{
    //    var filter = Builders<User>.Filter.Eq(x => x.Id, userId);
    //    return await _dbContext.Exists(filter);
    //}

    public async Task<bool> UpdateUserStatus(string id, ActiveStatus userStatus)
    {
        var entity = await FindAsync(id);
        entity.IsActive = userStatus == ActiveStatus.Active;
        entity.PhoneNumberConfirmed = true;
        entity.EmailConfirmed = true;
        var affectedRows = await UpdateAsync(entity);

        return affectedRows > 0;
    }

    public async Task<AppUser> SubmitUser(AppUser user)
    {
        await InsertAsync(user);

        return user;
    }

    #endregion
}
