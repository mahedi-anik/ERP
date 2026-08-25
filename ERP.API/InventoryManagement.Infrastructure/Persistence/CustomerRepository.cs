using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.CRM;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class CustomerRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Customer>(dbContext), ICustomerRepository
{
    public async Task<bool> BeAnExistingCustomer(string branchId, string customerName)
    {
        return await applicationDbContext.Customers.AnyAsync(x =>
            x.BranchId == branchId &&
            x.CustomerName == customerName);
    }

    public async Task<Customer> CreateCustomer(Customer customer)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        customer.CreatedDate = DateTime.UtcNow;
        customer.CreatedBy = authCtx.User.Id;

        await InsertAsync(customer);
        return customer;
    }

    public async Task<(long Count, Customer[] customers)> GetCustomers(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Customer, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.CustomerName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
                    .AsNoTracking()
                    .Include(i => i.Branch)
                    .Include(i => i.TransactionHead)
                    .Include(i => i.CustomerCategory)
                    .AsQueryable();

        var customers = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            customers is not null
                ? customers.ToArray()
                : Array.Empty<Customer>()
        );
    }

    public async Task<Customer> UpdateCustomer(Customer customer)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var customerEntity = await applicationDbContext.Customers.FirstOrDefaultAsync(a =>
                a.Id == customer.Id
            );
        if (customerEntity != null)
        {
            customerEntity.BranchId = customer.BranchId;
            customerEntity.CustomerCategoryId = customer.CustomerCategoryId;
            customerEntity.TransactionHeadId = customer.TransactionHeadId;
            customerEntity.CustomerName = customer.CustomerName;
            customerEntity.Mobile = customer.Mobile;
            customerEntity.Email = customer.Email;
            customerEntity.Address = customer.Address;
            customerEntity.IsCreditHold = customer.IsCreditHold;
            customerEntity.CreditLimit = customer.CreditLimit;
            customerEntity.PrimaryContactName = customer.PrimaryContactName;
            customerEntity.PrimaryContactPhone = customer.PrimaryContactPhone;
            customerEntity.PrimaryContactEmail = customer.PrimaryContactEmail;
            customerEntity.IsActive = customer.IsActive;
            customerEntity.ModifiedDate = DateTime.UtcNow;
            customerEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(customerEntity);
            return customerEntity;
        }
        return null;
    }
}
