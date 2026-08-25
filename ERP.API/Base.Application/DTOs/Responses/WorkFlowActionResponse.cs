using Base.Application.DTOs.Bases;
using Base.Domain.Enums;

namespace Base.Application.DTOs.Responses;

public class WorkFlowActionResponse : EntityBaseResponse
{
    public string WorkFlowStepId { get; set; }

    public string WorkFlowId { get; set; }

    public string Name { get; set; }

    public string PreCondition { get; set; }

    public string PreStatusId { get; set; }

    //public WorkFlowStatus PreStatus { get; set; }

    public string PostCondition { get; set; }

    public string PostStatusId { get; set; }

    //public WorkFlowStatus PostStatus { get; set; }

    public TransactionDirectionEnum TranDirection { get; set; }

    public WFReturnToTypeEnum? ReturnToType { get; set; }

    public string ConfirmationMessage { get; set; }

    public string SuccessMessage { get; set; }
}
