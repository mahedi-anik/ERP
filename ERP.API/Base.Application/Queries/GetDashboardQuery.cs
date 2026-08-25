using Base.Application.DTOs.Responses;
using MediatR;

namespace Base.Application.Queries;

public class GetDashboardQuery : IRequest<QueryRecordResponse<DashboardResponse>>
{
    public bool? InvalidateCache { get; set; }
}
