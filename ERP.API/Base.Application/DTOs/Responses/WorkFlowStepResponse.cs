using Base.Application.DTOs.Bases;
using Base.Domain.Enums;

namespace Base.Application.DTOs.Responses;

public class WorkFlowStepResponse : EntityBaseResponse
{
    public string WorkFlowStepId { get; set; }

    public string WorkFlowId { get; set; }

    public string Name { get; set; }

    public int StepNo { get; set; }

    public ActorTypeEnum ActorType { get; set; }

    public string ActorTypeId { get; set; }

    public string ActorTypeName { get; set; }

    public ActionPendingToTypeEnum ActionPendingToType { get; set; }

    public List<WorkFlowStepPendingToResponse> PendingToList { get; set; } = [];

    public List<WorkFlowActionResponse> WFActions { get; set; } = [];
}
