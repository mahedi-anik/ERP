using System.Data;
using System.Linq.Expressions;
using Base.Application.DTOs;
using Base.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Notification;
using Base.Domain.Entities.Workflows;
using Base.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Base.Application.Services;

public class WorkFlowTranService(
    IAuthenticationContextProvider authenticationContextProvider,
    IWorkFlowTranRepository wfTranRepository,
    IWorkFlowService wfService,
    IBaseRepository<WorkFlowStatus> workFlowStatusRepository,
    INotificationSetupService notificationSetupService,
    IEmailService emailService,
    IReminderService reminderService,
    IGenericRepository genericRepository
) : IWorkFlowTranService
{
    //public record WFTransactionPendingToUserDataParams(
    //    ModuleTypeEnum ModuleId,
    //    ModuleTypeEnum SubModuleId,
    //    string SourceId,
    //    string CurrentUserId
    //);

    //public record WFTransactionPendingToStepDataParam(
    //    ModuleTypeEnum ModuleId,
    //    ModuleTypeEnum SubModuleId,
    //    string SourceId,
    //    string WFId,
    //    string CurrentStepId,
    //    string WFTransactionId
    //);

    public async Task<List<WorkFlowTransaction>> GetWFTransactionPendingToStep(
        WorkFlowTransactionRequest rm
    )
    {
        // Find pending workflow transaction for current user.
        List<WorkFlowTransaction> workFlowTransactions = await wfTranRepository.FilterAsync(x =>
            x.ModuleId == rm.ModuleId
            && x.SubModuleId == rm.SubModuleId
            && x.SourceId == rm.SourceId
            && x.WorkFlowId == rm.WorkFlowId
            && x.WorkFlowStepId == rm.CurrentStepId
            && x.WorkFlowTranStatus == WorkFlowTranStatus.Pending
            && x.Id != rm.WorkFlowTransactionId
        );

        return workFlowTransactions;
    }

    public async Task<List<WorkFlowStatus>> GetWFStatusesAsync(string moduleId, string? subModuleId)
    {
        Expression<Func<WorkFlowStatus, bool>> filter = null;

        if (!moduleId.IsNullOrBlank())
        {
            filter = filter.And(x => x.ModuleId == moduleId);
        }

        if (!subModuleId.IsNullOrBlank())
        {
            filter = filter.And(x => x.SubModuleId == subModuleId);
        }

        return await workFlowStatusRepository.FilterAsync(filter);
    }

    public async Task<WorkFlowTransaction> GetWFTransactionPendingToUser(
        WorkFlowTransactionRequest rm
    )
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        WorkFlowTransaction workFlowTransaction;

        // Find peding workflow transaction for current user.
        var parameters = new SqlParameter[]
        {
            new()
            {
                ParameterName = "@ModuleId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.VarChar,
                Value = rm.ModuleId,
            },
            new()
            {
                ParameterName = "@SubModuleId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.VarChar,
                Value = rm.SubModuleId.GetValueOrDefault(),
            },
            new()
            {
                ParameterName = "@SourceId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.VarChar,
                Value = rm.SourceId.GetValueOrDefault(),
            },
            new()
            {
                ParameterName = "@UserId",
                Direction = ParameterDirection.Input,
                SqlDbType = SqlDbType.VarChar,
                Value = authContext.User.Id,
            },
        };

        var data = await genericRepository
            .GetDbContext()
            .WorkFlowTransactions.FromSqlRaw(
                "SP_GetWFTransactionPendingToUser @ModuleId, @SubModuleId, @SourceId, @UserId",
                parameters
            )
            .ToListAsync();

        workFlowTransaction =
            data.FirstOrDefault()
            ?? new WorkFlowTransaction()
            {
                ModuleId = rm.ModuleId,
                SubModuleId = rm.SubModuleId,
                SourceId = rm.SourceId,
                ActorType = ActorTypeEnum.User,
                ActorTypeId = authContext.User.Id,
                CycleNo = 1,
            };

        return workFlowTransaction;
    }

    public async Task<string> DoWorkFlowTransaction<T>(T command)
        where T : WorkFlowTranBaseCommand
    {
        if (command.WFTransactionModel == null)
            return string.Empty;

        var rm = command.WFTransactionModel;
        var currentWFTran = await GetWFTransactionPendingToUser(rm);

        var currentWFStep =
            await wfService.GetCurrentWFStep(rm)
            ?? throw new Exception("No step found, currentWFStep is null.");

        // Make WFEvent
        // var wfEvent = new WorkFlowEvent();

        // Prepare WFTransaction
        var currentWFAction =
            currentWFStep.WFActions.FirstOrDefault(x =>
                x.WorkFlowStepId == rm.CurrentStepId && x.Id == rm.CurrentActionId
            ) ?? throw new Exception("No action found");

        currentWFTran.WorkFlowId = currentWFStep.WorkFlowId;
        currentWFTran.WorkFlowStepId = currentWFStep.Id;
        currentWFTran.WorkFlowActionId = currentWFAction.Id;
        currentWFTran.WorkFlowStatusId = currentWFAction.PostStatusId;
        currentWFTran.ActorType = ActorTypeEnum.User;
        currentWFTran.ActorTypeId = rm.CurrentUserId;
        currentWFTran.ActionDate = currentWFTran.AssignDate = DateTime.Now;
        currentWFTran.WorkFlowTranStatus = WorkFlowTranStatus.Performed;
        currentWFTran.SpecialInstruction = rm.SpecialInstruction;
        currentWFTran.RejectReason = rm.RejectReason;
        currentWFTran.Remarks = rm.Remarks;
        currentWFTran.WorkFlowEventId = null;

        rm.WorkFlowTransactionId = currentWFTran.Id;

        List<WorkFlowStepPendingToResponse> pendingToList = null;
        if (currentWFAction.TranDirection == TransactionDirectionEnum.Forward)
        {
            pendingToList = await DoForwardTran(
                command: command,
                rm: rm,
                currentWFStep: currentWFStep,
                pendingToList: pendingToList
            );
        }
        else
        {
            pendingToList = await DoReverseTran(
                rm: rm,
                currentWFAction: currentWFAction,
                pendingToList: pendingToList
            );
        }

        List<WorkFlowTransaction> currentPendingWFTran = await GetWFTransactionPendingToStep(rm);
        currentPendingWFTran.ForEach(x =>
        {
            x.WorkFlowTranStatus = WorkFlowTranStatus.OverRided;
            currentWFTran.CycleNo = x.CycleNo;
        });

        var wfTrans = new List<WorkFlowTransaction> { currentWFTran };
        wfTrans.AddRange(currentPendingWFTran);

        if (pendingToList != null)
        {
            foreach (var pendingTo in pendingToList)
            {
                var nextWFTran = new WorkFlowTransaction
                {
                    ModuleId = currentWFTran.ModuleId,
                    SubModuleId = currentWFTran.SubModuleId,
                    SourceId = currentWFTran.SourceId,
                    WorkFlowId = pendingTo.WorkFlowId,
                    WorkFlowStepId = pendingTo.WorkFlowStepId,
                    WorkFlowActionId = null,
                    WorkFlowStatusId = null,
                    CycleNo = (short)(
                        currentWFTran.CycleNo
                        + (
                            currentWFAction.TranDirection == TransactionDirectionEnum.Forward
                                ? 0
                                : 1
                        )
                    ),
                    ActorType = pendingTo.ActorType,
                    ActorTypeId = pendingTo.ActorTypeId,
                    ActionDate = null,
                    AssignDate = currentWFTran.ActionDate.Value.AddMilliseconds(100),
                    WorkFlowTranStatus = WorkFlowTranStatus.Pending,
                };
                wfTrans.Add(nextWFTran);
            }
        }

        // Save WFTran
        await wfTranRepository.SaveWFTransactionAsync(items: wfTrans);

        var workflowStatus =
            await genericRepository
                .GetAsQueryable<WorkFlowStatus>()
                .FirstOrDefaultAsync(x => x.Id == currentWFAction.PostStatusId)
            ?? throw new DataException($"PostStatusId: {currentWFAction.PostStatusId} not exists.");

        return workflowStatus.Name;
    }

    private async Task<List<WorkFlowStepPendingToResponse>> DoForwardTran<T>(
        T command,
        WorkFlowTransactionResponse rm,
        WorkFlowStepResponse currentWFStep,
        List<WorkFlowStepPendingToResponse> pendingToList
    )
        where T : WorkFlowTranBaseCommand
    {
        List<WorkFlowStep> wfSteps = await wfService.GetCurrentWFSteps(rm);

        WorkFlowStep nextWFStep = null; // await _wfService.GetNextWFStep(rm, true);
        foreach (var wfstep in wfSteps.Where(x => x.StepNo > currentWFStep.StepNo))
        {
            if (
                wfstep.WFActions.Any(x =>
                    x.PreStatusId == rm.NextStatusId
                    && (
                        string.IsNullOrEmpty(x.PreCondition)
                        || command.EvaluateExpression(x.PreCondition)
                    )
                )
            )
            {
                nextWFStep = wfstep;
                break;
            }
        }

        if (nextWFStep != null)
        {
            pendingToList = await wfService.GetWFStepPendingToListAsync(
                wfStep: nextWFStep,
                referenceId: rm.ReferenceId
            );
        }

        return pendingToList;
    }

    private async Task<List<WorkFlowStepPendingToResponse>> DoReverseTran(
        WorkFlowTransactionResponse rm,
        WorkFlowActionResponse currentWFAction,
        List<WorkFlowStepPendingToResponse> pendingToList
    )
    {
        var previousWFTransactions = await wfTranRepository.GetWFTranHistoryAsync(rm);
        if (previousWFTransactions != null && previousWFTransactions.Count > 0)
        {
            if (currentWFAction.ReturnToType == WFReturnToTypeEnum.RetunToImmediate)
            {
                pendingToList =
                [
                    .. previousWFTransactions
                        .Select(x => new WorkFlowStepPendingToResponse
                        {
                            WorkFlowId = x.WorkFlowId,
                            WorkFlowStepId = x.WorkFlowStepId,
                            ActorType = x.ActorType,
                            ActorTypeId = x.ActorTypeId,
                            ActorTypeName = x.ActorTypeName,
                        })
                        .Take(1),
                ];
            }
            else if (currentWFAction.ReturnToType == WFReturnToTypeEnum.ReturnToInitiator)
            {
                pendingToList = previousWFTransactions
                    .Select(x => new WorkFlowStepPendingToResponse
                    {
                        WorkFlowId = x.WorkFlowId,
                        WorkFlowStepId = x.WorkFlowStepId,
                        ActorType = x.ActorType,
                        ActorTypeId = x.ActorTypeId,
                        ActorTypeName = x.ActorTypeName,
                    })
                    .TakeLast(1)
                    .ToList();
            }
            else
                throw new Exception("Not implemented for return to selected");
        }

        return pendingToList;
    }

    public async Task PerformNotificationActions<T>(T rm1, int? statusId)
        where T : WorkFlowTranBaseCommand
    {
        var rm = rm1.WFTransactionModel;

        if (rm != null)
        {
            if (statusId.HasValue)
            {
                // Send Notification(s)
                try
                {
                    List<NotificationSetupActionModel> notificationActions =
                        await notificationSetupService.GetNotificationSetupActionsByModuleActionAsync(
                            rm.ModuleId,
                            statusId.Value,
                            NotificationSetupType.General,
                            rm.Filter,
                            rm.Variables
                        );
                    _ = Task.Run(
                        async () => await SendNotifications(notificationActions, emailService)
                    );
                }
                catch (Exception) { }

                // Add Reminder(s)
                try
                {
                    List<NotificationSetupActionModel> reminderActions =
                        await notificationSetupService.GetNotificationSetupActionsByModuleActionAsync(
                            rm.ModuleId,
                            statusId.Value,
                            NotificationSetupType.Reminder,
                            rm.Filter,
                            rm.Variables
                        );
                    if (reminderActions != null)
                    {
                        var reminders = reminderActions
                            .Select(s => new Reminder()
                            {
                                SetupActionId = s.Id,
                                SourceId = rm.SourceId,
                            })
                            .ToList();
                        await genericRepository.InsertRangeAsync(reminders);
                    }
                }
                catch (Exception) { }
            }

            // Postpone Reminder
            try
            {
                var dbSet = genericRepository
                    .GetAsQueryable<Reminder>()
                    .Where(f => f.SourceId == rm.SourceId && !f.IsCompleted);

                var reminders = await dbSet.Include(i => i.SetupAction).ToListAsync();
                if (reminders != null)
                {
                    var cancelledReminders = reminders
                        .Select(f =>
                        {
                            var model = new ReminderEntityModel()
                            {
                                Reminder = f,
                                Params = [rm1.Entity],
                                Filter = rm.Filter,
                            };
                            if (reminderService.IsReminderApplicable(model).Result)
                            {
                                return f;
                            }
                            return null;
                        })
                        .Where(w => w != null)
                        .ToList();
                    cancelledReminders.ForEach(f => f.IsCompleted = true);
                    await genericRepository.InsertRangeAsync(reminders);
                }
            }
            catch (Exception) { }
        }
    }

    public async Task<List<WorkFlowTransactionDTO>> GetWFTranHistoryAsync(
        WorkFlowTransactionRequest rm
    )
    {
        var _dbContext = genericRepository.GetDbContext();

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

    public static async Task SendNotifications(
        List<NotificationSetupActionModel> actions,
        IEmailService emailService
    )
    {
        if (actions != null)
        {
            foreach (var action in actions)
            {
                if (action.ForEmail)
                {
                    await emailService.SendMail(
                        recipientList: action.RecipientList,
                        subject: action.EmailSubject,
                        body: action.EmailBody,
                        isBodyHTML: true,
                        ccList: action.AdditionalRecipientList
                    );
                }
                if (action.ForSMS) { }
                if (action.ForPush) { }
            }
        }
    }
}
