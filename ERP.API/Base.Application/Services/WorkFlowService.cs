using System.Data;
using System.Linq.Expressions;
using AutoMapper;
using Base.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.System;
using Base.Domain.Entities.Workflows;
using Base.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Base.Application.Services;

public class WorkFlowService(
    IAuthenticationContextProvider authenticationContextProvider,
    UserService userService,
    IWorkFlowRepository wfRepository,
    IWorkFlowStepRepository wfStepRepository,
    IGenericRepository genericRepository,
    IMapper mapper,
    IActionGroupRepository actionGroupRepository,
    IApprovalHierarchyRepository approvalHierarchyRepositoy
) : IWorkFlowService
{
    public async Task<WorkFlowStep> GetWFStep(string wfStepid)
    {
        return await wfStepRepository.GetWFStepAsync(wfStepid);
    }

    public async Task<WorkFlowStepResponse?> GetCurrentWFStep(WorkFlowTransactionRequest rm)
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        var currentUserId = authContext.User.Id;

        var currentStatus =
            await genericRepository.FindAsync<WorkFlowStatus>(f =>
                (f.ModuleId == null || f.ModuleId == rm.ModuleId)
                && (f.SubModuleId == null || f.SubModuleId == rm.SubModuleId)
                && f.Name.ToLower() == rm.CurrentStatus.ToLower()
            )
            ?? throw new DataException(
                $"No status found for ModuleId={rm.ModuleId}, SubModuleId={rm.SubModuleId}, Status={rm.CurrentStatus}"
            );

        WorkFlowStep? currentWFStep = null;

        List<WorkFlowStep> wfSteps = await wfStepRepository.GetCurrentWFSteps(
            rm.ModuleId,
            rm.SubModuleId,
            rm.SourceId,
            currentUserId
        );

        foreach (var wfStep in wfSteps)
        {
            if (wfStep.WFActions.Any(x => x.PreStatusId == currentStatus.Id))
            {
                if (wfStep.ActorType == ActorTypeEnum.Anybody)
                {
                    currentWFStep = wfStep;
                }
                else if (
                    wfStep.ActorType == ActorTypeEnum.User
                    && wfStep.ActorTypeId == currentUserId
                )
                {
                    currentWFStep = wfStep;
                }
                else if (wfStep.ActorType == ActorTypeEnum.Role)
                {
                    var users = await userService.GetUsersByRoleIdsAsync(
                        wfStep.ActorTypeId.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    );

                    if (users != null && users.Any(x => x.Id == currentUserId))
                    {
                        currentWFStep = wfStep;
                    }
                }
                else if (wfStep.ActorType == ActorTypeEnum.ActionGroup)
                {
                    var actionGroup = await actionGroupRepository.FindAsync(wfStep.ActorTypeId);

                    if (actionGroup != null)
                    {
                        switch (actionGroup.EntityType)
                        {
                            case ApprovalEntityType.Role:
                                {
                                    var users = await userService.GetUsersByActionGroupFilterAsync(
                                        actionGroup.Entities,
                                        rm.Filter
                                    );

                                    if (users.Any(x => x.Id == currentUserId))
                                        currentWFStep = wfStep;
                                }
                                break;
                            case ApprovalEntityType.User:
                                {
                                    if (
                                        actionGroup.Entities.Split(',').Any(x => x == currentUserId)
                                    )
                                        currentWFStep = wfStep;
                                }
                                break;
                        }
                    }
                }
                else if (wfStep.ActorType == ActorTypeEnum.ApprovalHierarchy)
                {
                    var hierarchyNodeId = wfStep.ActorTypeId;
                    var isUserExist = await wfStepRepository.IsUserExistInWorkFlowStepAsync(
                        hierarchyGroup: null,
                        hierarchyNodeId: hierarchyNodeId,
                        relativeHierarchyNodeId: null,
                        referenceId: rm.ReferenceId,
                        userId: currentUserId
                    );
                    if (isUserExist)
                    {
                        currentWFStep = wfStep;
                    }
                }
                else if (wfStep.ActorType == ActorTypeEnum.RelativeApprovalHierarchy)
                {
                    var hierarchyNodeId = wfStep.ActorTypeId;
                    var isUserExist = await wfStepRepository.IsUserExistInWorkFlowStepAsync(
                        hierarchyGroup: null,
                        hierarchyNodeId: null,
                        relativeHierarchyNodeId: hierarchyNodeId,
                        referenceId: rm.ReferenceId,
                        userId: currentUserId
                    );
                    if (isUserExist)
                    {
                        currentWFStep = wfStep;
                    }
                }
            }
        }

        if (currentWFStep != null)
        {
            currentWFStep.WFActions = currentWFStep.WFActions.FindAll(x =>
                x.PreStatusId == currentStatus.Id
            );

            var response = mapper.Map<WorkFlowStepResponse>(currentWFStep);
            return response;
        }

        return null;
    }

    public async Task<List<WorkFlowStep>> GetCurrentWFSteps(WorkFlowTransactionRequest rm)
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        var currentUserId = authContext.User.Id;

        return await wfStepRepository.GetCurrentWFSteps(
            rm.ModuleId,
            rm.SubModuleId,
            rm.SourceId,
            currentUserId
        );
    }

    public async Task<WorkFlowStepResponse> GetNextWFStep(
        WorkFlowTransactionRequest rm,
        string referenceId,
        bool includePendingToList
    )
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        var currentUserId = authContext.User.Id;

        WorkFlowStepResponse nextWFStepvm = null;
        List<WorkFlowStep> wfSteps = await wfStepRepository.GetCurrentWFSteps(
            rm.ModuleId,
            rm.SubModuleId,
            rm.SourceId,
            currentUserId
        );
        var nextWFStep = GetNextWFStep(rm, wfSteps.Skip(1).ToList());
        if (nextWFStep != null)
        {
            nextWFStepvm = mapper.Map<WorkFlowStepResponse>(nextWFStep);
            if (includePendingToList)
            {
                nextWFStepvm.PendingToList = await this.GetWFStepPendingToListAsync(
                    nextWFStep,
                    referenceId,
                    rm.Filter
                );
            }
        }
        return nextWFStepvm;
    }

    private WorkFlowStep GetNextWFStep(WorkFlowTransactionRequest rm, List<WorkFlowStep> wfSteps)
    {
        WorkFlowStep nextwfStep = null;
        foreach (var wfStep in wfSteps)
        {
            //if (wfStep.ActorType == ActorType.Anybody
            //    || wfStep.ActorType == ActorType.User
            //     || wfStep.ActorType == ActorType.Role
            //      || wfStep.ActorType == ActorType.ActionGroup)
            //{
            if (wfStep.WFActions.Any(x => x.PreStatusId == rm.NextStatusId))
            {
                nextwfStep = wfStep;
                break;
            }
            //}
            //else if (wfStep.ActorType == ActorType.ApprovalHierarchy)
            //{
            //    //TODO
            //}
        }
        return nextwfStep;
    }

    public async Task<List<WorkFlowStepPendingToResponse>> GetWFStepPendingToListAsync(
        WorkFlowStep wfStep,
        string referenceId,
        ActionGroupFilterModel filter = null
    )
    {
        var pendingTo = new List<WorkFlowStepPendingToResponse>();
        if (wfStep.ActionPendingToType == ActionPendingToTypeEnum.WFStep)
        {
            pendingTo.Add(
                new WorkFlowStepPendingToResponse
                {
                    WorkFlowId = wfStep.WorkFlowId,
                    WorkFlowStepId = wfStep.Id,
                    ActorType = wfStep.ActorType,
                    ActorTypeId = wfStep.ActorTypeId,
                    ActorTypeName = wfStep.Name,
                }
            );
        }
        else if (wfStep.ActorType == ActorTypeEnum.User)
        {
            var userModel = await userService.GetUser(wfStep.ActorTypeId);
            if (userModel != null)
            {
                pendingTo.Add(
                    new WorkFlowStepPendingToResponse
                    {
                        WorkFlowId = wfStep.WorkFlowId,
                        WorkFlowStepId = wfStep.Id,
                        ActorType = wfStep.ActorType,
                        ActorTypeId = userModel.Id,
                        ActorTypeName = userModel.UserName,
                    }
                );
            }
        }
        else if (wfStep.ActorType == ActorTypeEnum.Role)
        {
            var users = await userService.GetUsersByRoleIdsAsync(
                wfStep.ActorTypeId.Split(',', StringSplitOptions.RemoveEmptyEntries)
            );

            if (users != null)
            {
                foreach (var user in users)
                {
                    pendingTo.Add(
                        new WorkFlowStepPendingToResponse
                        {
                            WorkFlowId = wfStep.WorkFlowId,
                            WorkFlowStepId = wfStep.Id,
                            ActorType = wfStep.ActorType,
                            ActorTypeId = user.Id,
                            ActorTypeName = user.FirstName,
                        }
                    );
                }
            }
        }
        else if (wfStep.ActorType == ActorTypeEnum.ActionGroup)
        {
            var actionGroup = await actionGroupRepository.FindAsync(
                Convert.ToInt32(wfStep.ActorTypeId)
            );
            if (actionGroup != null)
            {
                List<UserMinimalResponse> users = null;
                switch (actionGroup.EntityType)
                {
                    case ApprovalEntityType.Role:
                        //users = await userService.GetUsersByActionGroupFilterAsync(
                        //    actionGroup.Entities,
                        //    filter
                        //);
                        break;
                    case ApprovalEntityType.User:
                        //users = await userService.GetUsersByIdsAsync(actionGroup.Entities);
                        break;
                }
                if (users != null)
                {
                    foreach (var user in users)
                    {
                        pendingTo.Add(
                            new WorkFlowStepPendingToResponse
                            {
                                WorkFlowId = wfStep.WorkFlowId,
                                WorkFlowStepId = wfStep.Id,
                                ActorType = wfStep.ActorType,
                                ActorTypeId = user.Id,
                                ActorTypeName = user.FirstName,
                            }
                        );
                    }
                }
            }
        }
        else if (wfStep.ActorType == ActorTypeEnum.ApprovalHierarchy)
        {
            var approvalHierarchyUsers =
                await approvalHierarchyRepositoy.GetApprovalHierarchyUsersAsync(
                    hierarchyGroup: null,
                    hierarchyNodeId: wfStep.ActorTypeId,
                    relativeHierarchyNodeId: null,
                    referenceId: referenceId,
                    currentUserId: null
                );
            if (approvalHierarchyUsers != null)
            {
                foreach (var user in approvalHierarchyUsers)
                {
                    pendingTo.Add(
                        new WorkFlowStepPendingToResponse
                        {
                            WorkFlowId = wfStep.WorkFlowId,
                            WorkFlowStepId = wfStep.Id,
                            ActorType = wfStep.ActorType,
                            ActorTypeId = user.UserId,
                            ActorTypeName = user.UserName,
                        }
                    );
                }
            }
        }
        else if (wfStep.ActorType == ActorTypeEnum.RelativeApprovalHierarchy)
        {
            var approvalHierarchyUsers =
                await approvalHierarchyRepositoy.GetApprovalHierarchyUsersAsync(
                    hierarchyGroup: null,
                    hierarchyNodeId: null,
                    relativeHierarchyNodeId: wfStep.ActorTypeId,
                    referenceId: referenceId,
                    currentUserId: null
                );
            if (approvalHierarchyUsers != null)
            {
                foreach (var user in approvalHierarchyUsers)
                {
                    pendingTo.Add(
                        new WorkFlowStepPendingToResponse
                        {
                            WorkFlowId = wfStep.WorkFlowId,
                            WorkFlowStepId = wfStep.Id,
                            ActorType = wfStep.ActorType,
                            ActorTypeId = user.UserId,
                            ActorTypeName = user.UserName,
                        }
                    );
                }
            }
        }
        return pendingTo;
    }

    public async Task<WorkFlow> GetById(string id)
    {
        return await wfRepository.FindAsync(id);
    }

    public async Task<IEnumerable<WorkFlow>> GetPagedData(
        Expression<Func<WorkFlow, bool>> filter,
        int page,
        int? pageSize
    )
    {
        return await wfRepository
            .GetAsQueryable(filter: filter, page: page, pageSize: pageSize)
            .ToListAsync();
    }

    public async Task SaveWorkFlow(WorkFlow requestModel, string userId)
    {
        var existingWorkFlow = await wfRepository.FindAsync(requestModel.Id);

        if (existingWorkFlow is not null)
        {
            requestModel.ModifiedBy = userId;
            await wfRepository.UpdateAsync(requestModel);
        }
        else
        {
            requestModel.CreatedBy = userId;
            await wfRepository.InsertAsync(requestModel);
        }
    }
}
