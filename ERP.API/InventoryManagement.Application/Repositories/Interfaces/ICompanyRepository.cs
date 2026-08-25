using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface ICompanyRepository : IBaseRepository<Company>
{
    Task<(long Count, Company[] companies)> GetCompanies(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Company> UpdateCompany(Company company);

}
