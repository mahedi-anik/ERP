using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.Interface;
using Base.Domain.Enums;

namespace Base.Application.Specifications;

public sealed class OrganizationalSubscriptionSpecification<TEntity>(
    Expression<Func<TEntity, bool>> baseExpression,
    AuthenticationContext authContext,
    string? organizationId = null
) : FilterSpecification<TEntity>(baseExpression)
    where TEntity : IOrganizationalEntityBase, new()
{
    public override IQueryable<TEntity> Apply(
        ApplicationDbContext dBContext,
        IQueryable<TEntity> data,
        CancellationToken cancellationToken
    )
    {
        if (Criteria is not null)
        {
            data = data.Where(Criteria);
        }

        if (authContext.IsSuperAdminUser())
        {
            organizationId ??= authContext.User.OrganizationId;

            data = data.Where(x => x.OrganizationId == organizationId);
        }
        else if (authContext.IsTenantAdminUser())
        {
            organizationId = authContext.User.OrganizationId;

            data = data.Where(x => x.OrganizationId == organizationId);
        }
        else
        {
            data = data.Where(x =>
                dBContext
                    .Set<EntitySubscriptionSetting>()
                    .Any(s =>
                        s.SubscriberId == authContext.User.Id
                        && s.SubscriberType == SubscriberType.USER
                        && s.EntityType == EntityTypeEnum.Organization
                        && s.EntityId == x.OrganizationId
                    )
            );
        }

        return data;

        //data = data.Where(x =>
        //       dBContext.Set<EntitySubscriptionSetting>().Where(s => s.SubscriberId == userId
        //             && s.SubscriberType == SubscriberType.USER
        //             //&& s.EntityId == organizationId
        //             && s.EntityType == EntityTypeEnum.Organization).Select(s => s.EntityId).Contains(x.OrganizationId));

        //data = from e in data
        //       join s in dBContext.Set<EntitySubscriptionSetting>()
        //           on e.OrganizationId equals s.EntityId
        //       where s.SubscriberId == userId
        //             && s.SubscriberType == SubscriberType.USER
        //             //&& s.EntityId == organizationId
        //             && s.EntityType == EntityTypeEnum.Organization
        //       select e;

        //return await data.ToListAsync(cancellationToken);
    }
}
