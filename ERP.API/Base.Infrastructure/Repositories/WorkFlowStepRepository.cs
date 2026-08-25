using Application.DataModel.Context;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Workflows;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Repositories;

public class WorkFlowStepRepository(
    ApplicationDbContext context,
    IApprovalHierarchyRepository approvalHierarchyRepositoy
) : BaseRepository<WorkFlowStep>(context), IWorkFlowStepRepository
{
    public async Task<WorkFlowStep> GetWFStepAsync(string wfStepid)
    {
        return await _dbSet
            .Where(x => x.Id == wfStepid)
            .Include(y => y.WFActions)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Find the last Pending to steps and return the remaining steps including the pending step
    /// </summary>
    /// <param name="moduleId"></param>
    /// <param name="submoduleId"></param>
    /// <param name="sourceId"></param>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<List<WorkFlowStep>> GetCurrentWFSteps(
        string moduleId,
        string submoduleId,
        string sourceId,
        string userId
    )
    {
        var lastStepNo = await _dbContext
            .WorkFlowTransactions.Join(
                _dbContext.WorkFlowSteps,
                t => t.WorkFlowStepId,
                s => s.Id,
                (t, s) =>
                    new
                    {
                        t.ModuleId,
                        t.SubModuleId,
                        t.SourceId,
                        s.StepNo,
                        t.ActionDate,
                        t.CycleNo,
                    }
            )
            .Where(x =>
                x.ModuleId == moduleId && x.SubModuleId == submoduleId && x.SourceId == sourceId
            )
            .OrderByDescending(x =>
                x.ActionDate ?? DateTime.Today.AddDays(100 * x.CycleNo + x.StepNo)
            )
            .Select(x => x.StepNo)
            .FirstOrDefaultAsync();

        var wfSteps = await _dbContext
            .WorkFlowSteps.Join(
                _dbContext.WorkFlow,
                ws => ws.WorkFlowId,
                w => w.Id,
                (ws, w) => new { w.ModuleId, WFStep = ws }
            )
            .Where(x => x.ModuleId == moduleId && x.WFStep.StepNo >= lastStepNo)
            .AsNoTracking()
            .Select(y => y.WFStep)
            .Include(z => z.WFActions)
            .ToListAsync();

        return wfSteps;
    }

    public async Task<bool> IsUserExistInWorkFlowStepAsync(
        string? hierarchyGroup,
        string? hierarchyNodeId,
        string? relativeHierarchyNodeId,
        string referenceId,
        string userId
    )
    {
        //wfStep.ActorType == ActorTypeEnum.ApprovalHierarchy
        var approvalHierarchyUsers =
            await approvalHierarchyRepositoy.GetApprovalHierarchyUsersAsync(
                hierarchyGroup: hierarchyGroup,
                hierarchyNodeId: hierarchyNodeId,
                relativeHierarchyNodeId: relativeHierarchyNodeId,
                referenceId: referenceId,
                currentUserId: userId
            );

        return approvalHierarchyUsers.Any(x => x.UserId == userId);
    }
}
