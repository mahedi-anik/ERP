using Base.Application.DTOs.Responses;
using MediatR;

namespace Base.Application.DTOs.Requests;

public class QueryRequestBase<T> : IRequest<QueryRecordsResponse<T>>
{
}   
