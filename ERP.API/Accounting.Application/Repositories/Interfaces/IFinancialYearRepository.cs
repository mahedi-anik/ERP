using Base.Domain.Entities.Accounting;
using Base.Application.Repositories.Interfaces;

namespace Accounting.Application.Repositories.Interfaces;

public interface IFinancialYearRepository : IBaseRepository<FinancialYear>
{
    Task<(long Count, FinancialYear[] financialYears)> GetFinancialYears(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<FinancialYear> CreateFinancialYear(FinancialYear financialYear);
    Task<FinancialYear> UpdateFinancialYear(FinancialYear financialYear);
    Task<bool> BeAnExistingFinancialYear(
        string financialYearName,
        DateTime startDate,
        DateTime endDate
    );
    Task<bool> IsSequenceIdExisting(int? sequenceId);
    Task<bool> DeleteFinancialYear(string id);
}
