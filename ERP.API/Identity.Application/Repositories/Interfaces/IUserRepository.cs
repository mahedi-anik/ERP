using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;

namespace Identity.Application.Repositories.Interfaces;

public interface IUserRepository : IBaseRepository<AppUser>
{
    //Task<User> CreateUser(User user, string password, string[] roles);

    Task<AppUser> UpdateUser(AppUser user, string[] roles);

    Task<bool> DeleteUser(string id);

    Task<UserRoleMap[]> UpdateUserRoles(string userId, string[] roleNames);

    Task<bool> BeAnExistingUser(string userName);

    Task<bool> BeAnExistingUserEmail(string userName);

    Task<bool> BeAnExistingPhoneNumber(string phoneNumber);

    Task<bool> BeValidUserNamePassword(string userName, string password);

    Task<bool> BeActiveUser(string userName);

    Task<bool> BeValidUserPassword(string userId, string password);

    Task<AppUser> AuthenticateUserAsync(string userName, string password);

    Task<AppUser> GetUserById(string userId);

    //Task<User> GetUser(int userId);

    Task<(long Count, AppUser[] Users)> GetUsers(string searchTerm, int pageIndex, int pageSize);

    //Task<bool> BeAnExistingUser(int userId);

    Task<AppUser> GetUserByEmail(string userName);

    //Task<User> UpdateUserPassword(string userId, string password);

    Task<bool> UpdateUserStatus(string id, ActiveStatus userStatus);

    Task<AppUser> SubmitUser(AppUser user);
}
