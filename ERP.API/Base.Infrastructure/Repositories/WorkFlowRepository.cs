using Application.DataModel.Context;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Workflows;

namespace Base.Infrastructure.Repositories;

public class WorkFlowRepository(ApplicationDbContext context)
    : BaseRepository<WorkFlow>(context),
        IWorkFlowRepository
{
    public Task<WorkFlow> UpdateWorkFlow(WorkFlow workFlow)
    {
        throw new NotImplementedException();
    }
}
