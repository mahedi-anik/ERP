using Base.Domain.Entities.Workflows;

namespace Base.Application.Repositories.Interfaces;

public interface IWorkFlowRepository : IBaseRepository<WorkFlow>
{
    Task<WorkFlow> UpdateWorkFlow(WorkFlow workFlow);
}
