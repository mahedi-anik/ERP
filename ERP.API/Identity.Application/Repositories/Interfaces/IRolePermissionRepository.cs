using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;

namespace Identity.Application.Repositories.Interfaces;

public interface IRolePermissionRepository : IBaseRepository<FeatureRoleMap> { }
