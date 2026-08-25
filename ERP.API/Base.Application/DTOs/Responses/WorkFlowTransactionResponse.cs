using Base.Application.DTOs.Requests;

namespace Base.Application.DTOs.Responses;

public class WorkFlowTransactionResponse : WorkFlowTransactionRequest
{
    public string CurrentActionId { get; set; } = string.Empty;
    public string CurrentUserId { get; set; } = string.Empty;

    public string NextStepId { get; set; } = string.Empty;
    public string NextActionId { get; set; } = string.Empty;
    public string NextUserId { get; set; } = string.Empty;

    public string ConfirmationMessage { get; set; } = string.Empty;
    public string SuccessMessage { get; set; } = string.Empty;

    public string SpecialInstruction { get; set; } = string.Empty;
    public string RejectReason { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;

    public object[] Variables { get; set; } = { };
}
