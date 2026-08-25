using System.Linq.Expressions;
using Accounting.Application.Repositories.Interfaces;
using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Accounting;
using Base.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infrastructure.Persistence;

public class FinancialYearRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext ApplicationDbContext
) : BaseRepository<FinancialYear>(dbContext), IFinancialYearRepository
{
    #region Fields

    private readonly IAuthenticationContextProvider _authenticationContextProvider =
        authenticationContextProvider;
    private readonly ApplicationDbContext _applicationDbContext = ApplicationDbContext;

    #endregion
    #region Ctor
    #endregion

    #region Methods
    public async Task<bool> BeAnExistingFinancialYear(
        string financialYearName,
        DateTime startDate,
        DateTime endDate
    )
    {
        return await _applicationDbContext.FinancialYears.AnyAsync(x =>
            x.FinancialYearName == financialYearName
            && x.StartDate == startDate
            && x.EndDate == endDate
        );
    }

    public async Task<FinancialYear> CreateFinancialYear(FinancialYear financialYear)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var financialYearEntity = new FinancialYear
        {
            SequenceId = financialYear.SequenceId,
            FinancialYearName = financialYear.FinancialYearName,
            StartDate = financialYear.StartDate,
            EndDate = financialYear.EndDate,
            IsActive = financialYear.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(financialYearEntity);
        return financialYear;
    }

    public async Task<(long Count, FinancialYear[] financialYears)> GetFinancialYears(
        string searchTerm,
        int pageIndex,
        int pageSize
    )
    {
        Expression<Func<FinancialYear, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.FinancialYearName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var FinancialYear = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            FinancialYear is not null ? FinancialYear.ToArray() : Array.Empty<FinancialYear>()
        );
    }

    public async Task<bool> IsSequenceIdExisting(int? sequenceId)
    {
        return await _applicationDbContext.FinancialYears.AnyAsync(x => x.SequenceId == sequenceId);
    }

    public async Task<FinancialYear> UpdateFinancialYear(FinancialYear financialYear)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var financialYearEntity = await _applicationDbContext.FinancialYears.FirstOrDefaultAsync(
            a => a.Id == financialYear.Id
        );
        if (financialYearEntity != null)
        {
            financialYearEntity.SequenceId = financialYear.SequenceId;
            financialYearEntity.FinancialYearName = financialYear.FinancialYearName;
            financialYearEntity.StartDate = financialYear.StartDate;
            financialYearEntity.EndDate = financialYear.EndDate;
            financialYearEntity.IsActive = financialYear.IsActive;
            financialYearEntity.ModifiedDate = DateTime.UtcNow;
            financialYearEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(financialYearEntity);
            return financialYearEntity;
        }
        return null;
    }

    public async Task<bool> DeleteFinancialYear(string id)
    {
        var authCtx = _authenticationContextProvider.GetAuthenticationContext();
        var financialYearEntity = await _applicationDbContext.FinancialYears.FirstOrDefaultAsync(
            a => a.Id == id
        );
        if (financialYearEntity != null)
        {
            financialYearEntity.IsActive = false;
            financialYearEntity.ModifiedDate = DateTime.UtcNow;
            financialYearEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(financialYearEntity);
            return true;
        }
        return false;
    }
    #endregion
}
