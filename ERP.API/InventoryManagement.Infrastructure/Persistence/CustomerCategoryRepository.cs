using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.CRM;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class CustomerCategoryRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<CustomerCategory>(dbContext), ICustomerCategoryRepository
{
    public async Task<bool> BeAnExistingCustomerCategory(string categoryName)
    {
        return await applicationDbContext.CustomerCategories.AnyAsync(x =>
            x.CategoryName == categoryName);
    }

    public async Task<CustomerCategory> CreateCustomerCategory(CustomerCategory customerCategory)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        customerCategory.CreatedDate = DateTime.UtcNow;
        customerCategory.CreatedBy = authCtx.User.Id;

        await InsertAsync(customerCategory);
        return customerCategory;
    }

    public async Task<(long Count, CustomerCategory[] customerCategories)> GetCustomerCategories(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<CustomerCategory, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.CategoryName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var customerCategories = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            customerCategories is not null
                ? customerCategories.ToArray()
                : Array.Empty<CustomerCategory>()
        );
    }

    public async Task<CustomerCategory> UpdateCustomerCategory(CustomerCategory customerCategory)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var customerCategoryEntity = await applicationDbContext.CustomerCategories.FirstOrDefaultAsync(a =>
                a.Id == customerCategory.Id
            );
        if (customerCategoryEntity != null)
        {
            customerCategoryEntity.CategoryName = customerCategory.CategoryName;
            customerCategoryEntity.Description = customerCategory.Description;
            customerCategoryEntity.IsActive = customerCategory.IsActive;
            customerCategoryEntity.ModifiedDate = DateTime.UtcNow;
            customerCategoryEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(customerCategoryEntity);
            return customerCategoryEntity;
        }
        return null;
    }
}
