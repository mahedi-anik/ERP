using Base.Domain.Entities.Identity;

namespace Identity.Application.Services.Interfaces;

public interface IUserDomainService
{
    Task<AppUser> CreateUser(AppUser user, string password, string[] roles);

    Task<AppUser> UpdateUser(AppUser user, string[] roles);

    Task UpdateUserEntityMap(string userId, string? memberId, string organizationId);
}
