using Base.Domain.Enums;

namespace Base.Application.DTOs;

public class WorkFlowTransactionDTO
{
    public string WorkFlowTransactionId { get; set; } = string.Empty;

    public string ModuleId { get; set; } = string.Empty;

    public string SubModuleId { get; set; } = string.Empty;

    public string SourceId { get; set; } = string.Empty;

    public string WorkFlowId { get; set; } = string.Empty;

    public string WorkFlowStepId { get; set; } = string.Empty;

    public string WorkFlowActionId { get; set; } = string.Empty;

    public string WorkFlowStatusId { get; set; } = string.Empty;

    public DateTime AssignDate { get; set; }

    public ActorTypeEnum ActorType { get; set; }

    public string ActorTypeId { get; set; } = string.Empty;

    public string ActorTypeName { get; set; } = string.Empty;

    public DateTime? ActionDate { get; set; }

    public WorkFlowTranStatus WorkFlowTranStatus { get; set; }

    public short CycleNo { get; set; }

    public int? WorkFlowEventId { get; set; }

    public string SpecialInstruction { get; set; } = string.Empty;

    public string RejectReason { get; set; } = string.Empty;

    public string Remarks { get; set; } = string.Empty;
}
