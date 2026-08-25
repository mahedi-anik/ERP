using Base.Domain.Entities.Workflows;

namespace Base.Application.DTOs.Responses;

public class WorkFlowForUserResponse
{
    public WorkFlowTransaction wfTran { get; set; }

    public List<WorkFlowActionResponse> WFActions { get; set; }

    public List<WorkFlowTransactionDTO> WFTranHistory { get; set; }
}
