using Application.DataModel.Context;
using Base.Application.DTOs;
using Base.Application.DTOs.Requests;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Workflows;
using Base.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Base.Infrastructure.Repositories;

public class WorkFlowTranRepository(ApplicationDbContext dbContext)
    : BaseRepository<WorkFlowTransaction>(dbContext),
        IWorkFlowTranRepository
{
    public async Task SaveWFTransactionAsync(List<WorkFlowTransaction> items)
    {
        var existingItems = await _dbContext
            .WorkFlowTransactions.Where(x => items.Select(i => i.Id).Contains(x.Id))
            .ToListAsync();

        var itemsToAdd = items.Where(x => !existingItems.Select(e => e.Id).Contains(x.Id)).ToList();

        if (itemsToAdd.Count != 0)
        {
            _dbContext.WorkFlowTransactions.AddRange(itemsToAdd);
        }

        if (existingItems.Count != 0)
        {
            _dbContext.WorkFlowTransactions.UpdateRange(existingItems);
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<WorkFlowTransactionDTO>> GetWFTranHistoryAsync(
        WorkFlowTransactionRequest rm
    )
    {
        var wftrans = await _dbContext
            .WorkFlowTransactions.Join(
                _dbContext.Users,
                wf => new { wf.ActorTypeId, wf.ActorType },
                usr => new { ActorTypeId = usr.Id, ActorType = ActorTypeEnum.User },
                (wf, usr) =>
                    new WorkFlowTransactionDTO
                    {
                        ActionDate = wf.ActionDate,
                        ActorType = wf.ActorType,
                        ActorTypeId = wf.ActorTypeId,
                        ActorTypeName = usr.FirstName + " " + usr.LastName,
                        AssignDate = wf.AssignDate,
                        CycleNo = wf.CycleNo,
                        ModuleId = wf.ModuleId,
                        SourceId = wf.SourceId,
                        SubModuleId = wf.SubModuleId,
                        WorkFlowActionId = wf.WorkFlowActionId,
                        WorkFlowEventId = wf.WorkFlowEventId,
                        WorkFlowId = wf.WorkFlowId,
                        WorkFlowStatusId = wf.WorkFlowStatusId,
                        WorkFlowStepId = wf.WorkFlowStepId,
                        WorkFlowTransactionId = wf.Id,
                        WorkFlowTranStatus = wf.WorkFlowTranStatus,
                        SpecialInstruction = wf.SpecialInstruction,
                        RejectReason = wf.RejectReason,
                        Remarks = wf.Remarks,
                    }
            )
            .Where(x =>
                x.ModuleId == rm.ModuleId
                && x.SubModuleId == rm.SubModuleId
                && x.SourceId == rm.SourceId
                && x.WorkFlowTranStatus == WorkFlowTranStatus.Performed
            )
            .OrderByDescending(y => y.ActionDate)
            .ToListAsync();

        return wftrans;
    }
}
