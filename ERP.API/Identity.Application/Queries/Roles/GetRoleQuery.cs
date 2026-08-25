using Base.Application.DTOs.Responses;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.Roles;

public class GetRoleQuery : IRequest<QueryRecordResponse<RoleResponse>>
{
    public string Id { get; set; }
}
