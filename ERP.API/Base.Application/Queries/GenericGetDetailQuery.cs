using Base.Application.DTOs.Responses;
using MediatR;

namespace Base.Application.Queries;

public class GenericGetDetailQuery : IRequest<QueryRecordResponse<UserResponse>>
{
    public string Id { get; set; } = string.Empty;
}
