using System.Linq.Expressions;
using Application.DataModel.Context;
using Base.Application.Specifications.Interfaces;
using Base.Domain.Entities.Identity;
using InventoryManagement.Application.DTOs.Results;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Specifications;

public sealed class GetDepositResultsSpecification(
    Expression<Func<DepositResult, bool>> baseExpression,
    AuthenticationContext authContext,
    string? organizationId = null
)
    : MemberSubscriptionSpecification<DepositResult>(
        baseExpression: baseExpression,
        authContext: authContext,
        organizationId: organizationId
    ),
        IProjectionSpecification<Deposit, DepositResult>
{
    public IQueryable<DepositResult> Apply(
        ApplicationDbContext dBContext,
        CancellationToken cancellationToken
    )
    {
        var dbSet = dBContext
            .Deposits.Include(i => i.Items)
            .ThenInclude(i => i.Member)
            .Include(i => i.Items)
            .ThenInclude(i => i.Account)
            .Join(
                dBContext.DepositItems,
                d => d.Id,
                di => di.DepositId,
                (d, di) =>
                    new DepositResult()
                    {
                        Deposit = d,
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
