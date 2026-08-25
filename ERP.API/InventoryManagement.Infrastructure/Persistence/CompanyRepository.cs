using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Company;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class CompanyRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Company>(dbContext), ICompanyRepository
{
    #region Methods
    public async Task<(long Count, Company[] companies)> GetCompanies(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Company, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.CompanyName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var companies = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            companies is not null
                ? companies.ToArray()
                : Array.Empty<Company>()
        );
    }

    public async Task<Company> UpdateCompany(Company company)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var companyEntity =
            await applicationDbContext.Companies.FirstOrDefaultAsync(a =>
                a.Id == company.Id
            );
        if (companyEntity != null)
        {
            companyEntity.CompanyName = company.CompanyName;
            companyEntity.Address = company.Address;
            companyEntity.PhoneNumber = company.PhoneNumber;
            companyEntity.OptionalPhoneNumber = company.OptionalPhoneNumber;
            companyEntity.Email = company.Email;
            companyEntity.Website = company.Website;
            companyEntity.TaxId = company.TaxId;
            companyEntity.IsActive = company.IsActive;
            companyEntity.ModifiedDate = DateTime.UtcNow;
            companyEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(companyEntity);
            return companyEntity;
        }
        return null;
    }
    #endregion
}
