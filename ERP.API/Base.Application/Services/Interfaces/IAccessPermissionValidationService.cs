using Base.Domain.Entities.Base;

namespace Base.Application.Services.Interfaces;

public interface IAccessPermissionValidationService
{
    Task<bool> MustHaveViewPermission<TEntity>(string id, CancellationToken token)
        where TEntity : OrganizationalEntityBase;
    Task<bool> MustHaveEditPermission<TEntity>(string id, CancellationToken token)
        where TEntity : OrganizationalEntityBase;
    Task<bool> MustHaveDeletePermission<TEntity>(string id, CancellationToken token)
        where TEntity : OrganizationalEntityBase;
}
