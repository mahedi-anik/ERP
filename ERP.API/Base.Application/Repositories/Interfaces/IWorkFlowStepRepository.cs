using Base.Domain.Entities.Workflows;

namespace Base.Application.Repositories.Interfaces;

public interface IWorkFlowStepRepository : IBaseRepository<WorkFlowStep>
{
    Task<WorkFlowStep> GetWFStepAsync(string wfStepid);

    Task<List<WorkFlowStep>> GetCurrentWFSteps(
        string moduleId,
        string submoduleId,
        string sourceId,
        string userId
    );

    Task<bool> IsUserExistInWorkFlowStepAsync(
        string? hierarchyGroup,
        string hierarchyNodeId,
        string relativeHierarchyNodeId,
        string referenceId,
        string userId
    );
}
