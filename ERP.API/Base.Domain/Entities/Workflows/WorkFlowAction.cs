using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Workflows;

public class WorkFlowAction : EntityBase
{
    public string WorkFlowStepId { get; set; }

    [ForeignKey(nameof(WorkFlowStepId))]
    public WorkFlowStep WorkFlowStep { get; set; }

    public string WorkFlowId { get; set; }

    [StringLength(100)]
    public string Name { get; set; }

    [StringLength(200)]
    public string PreCondition { get; set; }

    public string PreStatusId { get; set; }

    [ForeignKey(nameof(PreStatusId))]
    public WorkFlowStatus PreStatus { get; set; }

    [StringLength(200)]
    public string PostCondition { get; set; }

    public string PostStatusId { get; set; }

    [ForeignKey(nameof(PostStatusId))]
    public WorkFlowStatus PostStatus { get; set; }

    public TransactionDirectionEnum TranDirection { get; set; }

    public WFReturnToTypeEnum? ReturnToType { get; set; }

    [StringLength(100)]
    public string ConfirmationMessage { get; set; }

    [StringLength(100)]
    public string SuccessMessage { get; set; }
}
