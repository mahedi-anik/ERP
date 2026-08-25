using Identity.Domain.Entities;

namespace Identity.Domain.Repositories.Interfaces
{
    public interface IClaimPermissionRepository
    {
        Task<bool> BeAnExistingClaimPermission(string claim);

        Task<RoleClaimMap[]> GetClaimsForRoleIds(string[] roleIds);

        Task<ClaimPermission[]> GetClaimsForClaimNames(string[] claimNames);

        Task<ClaimPermission> AddClaimPermission(ClaimPermission claimPermission);

        Task<(long Count, ClaimPermission[] ClaimPermissions)> GetClaims();

        Task<ClaimPermission[]> GetUserClaims(int userId);
    }
}
