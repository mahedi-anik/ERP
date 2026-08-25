using Base.Application.DTOs.Responses;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.Users;

public class GetLoggedInUserQuery : IRequest<QueryRecordResponse<LoggedInUserResponse>> { }
