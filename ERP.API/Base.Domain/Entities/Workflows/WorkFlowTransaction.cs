using System.ComponentModel.DataAnnotations;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Workflows;

public class WorkFlowTransaction : OrganizationalEntityBase
{
    public string ModuleId { get; set; }

    public string SubModuleId { get; set; }

    public string SourceId { get; set; }

    public string WorkFlowId { get; set; }

    public string WorkFlowStepId { get; set; }

    public string WorkFlowActionId { get; set; }

    public string WorkFlowStatusId { get; set; }

    public DateTime AssignDate { get; set; }

    public ActorTypeEnum ActorType { get; set; }

    [StringLength(50)]
    public string ActorTypeId { get; set; }

    public DateTime? ActionDate { get; set; }

    public WorkFlowTranStatus WorkFlowTranStatus { get; set; }

    public short CycleNo { get; set; }

    public int? WorkFlowEventId { get; set; }

    [StringLength(500)]
    public string SpecialInstruction { get; set; }

    [StringLength(500)]
    public string RejectReason { get; set; }

    [StringLength(500)]
    public string Remarks { get; set; }
}
