using Base.Application.DTOs.Requests;
using Base.Domain.Entities.Workflows;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowStatusesQuery : GenericDetailsPaginatedQueryBase<WorkFlowStatus>
{
    public string ModuleId { get; set; } = string.Empty;

    public string? SubModuleId { get; set; }
}
