using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Specifications.Interfaces;
using Base.Domain.Entities.Identity;
using InventoryManagement.Application.DTOs.Results;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Specifications;

public sealed class GetAdjustmentResultsSpecification(
    Expression<Func<AdjustmentResult, bool>> baseExpression,
    AuthenticationContext authContext,
    string? organizationId = null
)
    : MemberSubscriptionSpecification<AdjustmentResult>(
        baseExpression: baseExpression,
        authContext: authContext,
        organizationId: organizationId
    ),
        IProjectionSpecification<Adjustment, AdjustmentResult>
{
    public IQueryable<AdjustmentResult> Apply(
        ApplicationDbContext dBContext,
        CancellationToken cancellationToken
    )
    {
        var dbSet = dBContext
            .Adjustments.Include(i => i.Items)
            .ThenInclude(i => i.Member)
            .Include(i => i.Items)
            .ThenInclude(i => i.Account)
            .Join(
                dBContext.AdjustmentItems,
                d => d.Id,
                di => di.AdjustmentId,
                (d, di) =>
                    new AdjustmentResult()
                    {
                        Adjustment = d,
                        OrganizationId = d.OrganizationId,
                        Member = di.Member,
                        Account = di.Account,
                        MemberId = di.MemberId,
                        AccountId = di.AccountId,
                        CreatedBy = d.CreatedBy,
                    }
            );

        dbSet = base.Apply(dBContext, dbSet, cancellationToken);

        return dbSet;
    }
}
