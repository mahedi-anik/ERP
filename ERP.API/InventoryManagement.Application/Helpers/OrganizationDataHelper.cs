using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using InventoryManagement.Application.Helpers.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace InventoryManagement.Application.Helpers;

public class OrganizationDataHelper(IGenericRepository genericRepository) : IOrganizationDataHelper
{
    public async Task<Organization[]> GetOrganizations(string[] organizationIds)
    {
        // Include Organization Payment Rules.
        Func<IQueryable<Organization>, IIncludableQueryable<Organization, object>> includes =
            query =>
                query.Include(r => r.OrganizationSetting).Include(r => r.ScheduleGenerationRules);

        var organizations = await genericRepository.FindAllAsync(
            dataFilters: x => organizationIds.Contains(x.Id),
            includes: includes
        );

        return [.. organizations.Records];
    }
}
