using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowQuery : IRequest<QueryRecordResponse<WorkFlowResponse>>
{
    public string Id { get; set; }
}
