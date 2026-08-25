using Base.Domain.Entities.Identity;

namespace Identity.Application.Services.Interfaces;

public interface IOrganizationFeatureService
{
    Task AddOrUpdateOrganizationFeatureMaps(Organization organization, string[] features);
}
