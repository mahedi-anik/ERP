using Base.Domain.Enums;

namespace Base.Application.DTOs.Responses;

public class WorkFlowStepPendingToResponse
{
    public string WorkFlowStepId { get; set; }

    public string WorkFlowId { get; set; }

    public ActorTypeEnum ActorType { get; set; }

    public string ActorTypeId { get; set; }

    public string ActorTypeName { get; set; }
}
