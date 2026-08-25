using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;

namespace Identity.Application.Repositories.Interfaces;

public interface IRoleRepository : IBaseRepository<AppRole>
{
    Task<bool> BeAnExistingRole(string role);

    //Task<bool> BeAnExistingRoleById(int roleId);

    Task<AppRole> AddRole(AppRole role, string[] features);

    Task<AppRole> UpdateRole(string roleId, string[] features);

    Task<AppRole[]> GetRolesByNames(string[] names, string organizationId);

    Task<UserRoleMap[]> GetUserRoles(string userId);

    Task<(long Count, AppRole[] Roles)> GetRoles(string searchTerm, int pageIndex, int pageSize);

    Task<(long Count, AppRole[] Roles)> GetRolesByUserId(string userId);
}
