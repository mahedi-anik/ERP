using Base.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using Base.Application.Validators.Interface;

namespace Identity.Application.Queries.Users;

public class GetUsersQuery
    : GenericDetailsPaginatedQueryBase<UserResponse>,
        IHasValidOrganizationContext
{
    public string? OrganizationId { get; set; }

    public bool? IsActive { get; set; }
}
