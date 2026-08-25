using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.HRM;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class DepartmentRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Department>(dbContext), IDepartmentRepository
{
    public async Task<bool> BeAnExistingDepartment(string departmentName)
    {
        return await applicationDbContext.Departments.AnyAsync(x =>
            x.DepartmentName == departmentName);
    }

    public async Task<Department> CreateDepartment(Department department)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        department.CreatedDate = DateTime.UtcNow;
        department.CreatedBy = authCtx.User.Id;

        await InsertAsync(department);
        return department;
    }

    public async Task<(long Count, Department[] departments)> GetDepartments(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Department, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.DepartmentName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var departments = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            departments is not null
                ? departments.ToArray()
                : Array.Empty<Department>()
        );
    }

    public async Task<Department> UpdateDepartment(Department department)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var departmentEntity = await applicationDbContext.Departments.FirstOrDefaultAsync(a =>
                a.Id == department.Id
            );
        if (departmentEntity != null)
        {
            departmentEntity.DepartmentName = department.DepartmentName;
            departmentEntity.Remarks = department.Remarks;
            departmentEntity.IsActive = department.IsActive;
            departmentEntity.ModifiedDate = DateTime.UtcNow;
            departmentEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(departmentEntity);
            return departmentEntity;
        }
        return null;
    }
}
