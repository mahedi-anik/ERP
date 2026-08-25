using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using MediatR;

namespace Identity.Application.Queries.Users;

public class GetUserRolesQuery : IRequest<QueryRecordsResponse<AppRole>>
{
    public string UserId { get; set; }
}
