using Base.Domain.Entities.System;

namespace Base.Application.DTOs.Requests;

public class WorkFlowTransactionRequest
{
    public string ModuleId { get; set; } = string.Empty;

    public string SubModuleId { get; set; } = string.Empty;

    public string SourceId { get; set; } = string.Empty;

    public string WorkFlowId { get; set; } = string.Empty;

    public string CurrentStepId { get; set; } = string.Empty;

    public string ReferenceId { get; set; } = string.Empty;

    public string CurrentStatus { get; set; } = string.Empty;

    public string NextStatusId { get; set; } = string.Empty;

    public ActionGroupFilterModel Filter { get; set; } = new ActionGroupFilterModel();

    public string WorkFlowTransactionId { get; set; } = string.Empty;
}
