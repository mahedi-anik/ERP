using Base.Application.DTOs.Requests;
using Base.Application.Validators.Interface;
using Identity.Application.DTOs.Responses;

namespace Identity.Application.Queries.Roles;

public class GetRolesQuery
    : GenericDetailsPaginatedQueryBase<RoleResponse>,
        IHasValidOrganizationContext
{
    public string? OrganizationId { get; set; }
}
