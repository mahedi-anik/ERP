using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Base.Application.Providers;

public class AuditTrailInterceptor(IAuthenticationContextProvider authContextProvider)
    : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result
    )
    {
        UpdateAuditTrail(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        UpdateAuditTrail(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void UpdateAuditTrail(DbContext context)
    {
        if (context == null)
            return;

        var authenticationContext = authContextProvider.GetAuthenticationContext();
        var currentUser =
            authenticationContext.User?.Id
            ?? throw new InvalidDataException(
                "User not found from Authentication Context provider."
            );
        var userOrganizationId =
            authenticationContext.User?.OrganizationId
            ?? throw new InvalidDataException(
                "User not found from Authentication Context provider."
            );

        var entries = context.ChangeTracker.Entries();

        var addedEntries = entries.Where(e => e.State == EntityState.Added);
        var editedEntries = entries.Where(e => e.State == EntityState.Modified);

        foreach (var entry in addedEntries.Where(e => e.Entity is IAuditableEntityBase))
        {
            var entity = (IAuditableEntityBase)entry.Entity;
            entity.CreatedBy = currentUser;
            entity.CreatedDate = DateTime.UtcNow; // Optional if the base class handles it
        }

        foreach (var entry in editedEntries.Where(e => e.Entity is IAuditableEntityBase))
        {
            var entity = (IAuditableEntityBase)entry.Entity;
            entity.ModifiedBy = currentUser;
            entity.ModifiedDate = DateTime.UtcNow; // Optional if the base class handles it
        }

        foreach (var entry in addedEntries.Where(e => e.Entity is IOrganizationalEntityBase))
        {
            var entity = (IOrganizationalEntityBase)entry.Entity;
            entity.OrganizationId = entity.OrganizationId.IsNullOrBlank()
                ? userOrganizationId
                : entity.OrganizationId;
        }
    }
}
