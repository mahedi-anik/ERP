using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.System;
using Microsoft.EntityFrameworkCore;

namespace Base.Application.Services;

public class DashboardDomainService(IGenericRepository genericRepository) : IDashboardDomainService
{
    public async Task<int> DeleteDashboard(string organizationId)
    {
        var dashboard = await genericRepository.FindAsync<Dashboard>(
            x => x.OrganizationId == organizationId,
            includes: x => x.Include(d => d.DashBoardDetails)
        );

        if (dashboard is null)
            return 0;

        if (dashboard.DashBoardDetails is not null && dashboard.DashBoardDetails.Count != 0)
            genericRepository.RemoveRange([.. dashboard.DashBoardDetails]);

        return await genericRepository.DeleteAsync(dashboard);
    }
}
