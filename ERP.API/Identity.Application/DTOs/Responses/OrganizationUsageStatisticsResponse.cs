using Base.Domain.Entities.Identity;

namespace Identity.Application.DTOs.Responses;

public class OrganizationUsageStatisticsResponse : OrganizationResponse
{
    public OrganizationUsageStatisticsResponse()
        : base() { }

    public OrganizationUsageStatisticsResponse(Organization organization)
        : base(organization) { }
}
