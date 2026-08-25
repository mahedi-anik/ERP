using Base.Application.DTOs.Bases;

namespace Base.Application.DTOs.Responses;

public class WorkFlowResponse : EntityBaseResponse
{
    public string Name { get; set; }

    public string ModuleId { get; set; }

    public string? SubModuleId { get; set; }

    public List<WorkFlowStepResponse> WorkFlowSteps { get; set; } = [];
}
