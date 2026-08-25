using Base.Domain.Entities.Identity;

namespace InventoryManagement.Application.Helpers.Interfaces;

public interface IOrganizationDataHelper
{
    Task<Organization[]> GetOrganizations(string[] organizationIds);
}
