using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Workflows;

public class WorkFlowStep : EntityBase
{
    public string WorkFlowId { get; set; }

    [ForeignKey(nameof(WorkFlowId))]
    public WorkFlow WorkFlow { get; set; }

    [StringLength(100)]
    public string Name { get; set; }

    public int StepNo { get; set; }

    public ActorTypeEnum ActorType { get; set; }

    [StringLength(50)]
    public string ActorTypeId { get; set; }

    public ActionPendingToTypeEnum ActionPendingToType { get; set; }

    public virtual List<WorkFlowAction> WFActions { get; set; }

    //WFOverriders
}
