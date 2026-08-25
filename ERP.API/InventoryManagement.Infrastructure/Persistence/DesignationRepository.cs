using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.HRM;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class DesignationRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Designation>(dbContext), IDesignationRepository
{
    public async Task<bool> BeAnExistingDesignation(string designationName)
    {
        return await applicationDbContext.Designations.AnyAsync(x =>
            x.DesignationName == designationName);
    }

    public async Task<Designation> CreateDesignation(Designation designation)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        designation.CreatedDate = DateTime.UtcNow;
        designation.CreatedBy = authCtx.User.Id;

        await InsertAsync(designation);
        return designation;
    }

    public async Task<(long Count, Designation[] designations)> GetDesignations(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Designation, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.DesignationName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
                    .AsNoTracking()
                    .Include(i => i.Department)
                    .AsQueryable();

        var designations = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            designations is not null
                ? designations.ToArray()
                : Array.Empty<Designation>()
        );
    }

    public async Task<(long Count, Designation[] designations)> GetDesignationsByDepartment(string departmentId)
    {
        Expression<Func<Designation, bool>> filter = f =>
            f.DepartmentId == departmentId;

        var count = await CountAsync(filter);

        var designations = await FilterAsync(filter);

        return (
            count,
            designations is not null
                ? designations.ToArray()
                : Array.Empty<Designation>()
                );
    }

    public async Task<Designation> UpdateDesignation(Designation designation)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var designationEntity = await applicationDbContext.Designations.FirstOrDefaultAsync(a =>
                a.Id == designation.Id
            );
        if (designationEntity != null)
        {
            designationEntity.DepartmentId = designation.DepartmentId;
            designationEntity.DesignationName = designation.DesignationName;
            designationEntity.Remarks = designation.Remarks;
            designationEntity.IsActive = designation.IsActive;
            designationEntity.ModifiedDate = DateTime.UtcNow;
            designationEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(designationEntity);
            return designationEntity;
        }
        return null;
    }
}
