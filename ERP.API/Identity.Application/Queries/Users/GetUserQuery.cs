using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.Users;

public class GetUserQuery : IRequest<QueryRecordResponse<UserResponse>>
{
    public string Id { get; set; }
}
