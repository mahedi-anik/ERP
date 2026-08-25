namespace Base.Application.Services.Interfaces;

public interface IDashboardDomainService
{
    Task<int> DeleteDashboard(string organizationId);
}
