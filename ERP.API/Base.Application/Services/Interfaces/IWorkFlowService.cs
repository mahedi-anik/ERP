using System.Linq.Expressions;
using Base.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using Base.Domain.Entities.System;
using Base.Domain.Entities.Workflows;

namespace Base.Application.Services.Interfaces;

public interface IWorkFlowService
{
    Task<WorkFlow> GetById(string id);

    Task<IEnumerable<WorkFlow>> GetPagedData(
        Expression<Func<WorkFlow, bool>> filter,
        int page,
        int? pageSize
    );

    Task SaveWorkFlow(WorkFlow requestModel, string userId);

    Task<WorkFlowStep> GetWFStep(string wfStepid);

    Task<List<WorkFlowStep>> GetCurrentWFSteps(WorkFlowTransactionRequest rm);

    Task<WorkFlowStepResponse?> GetCurrentWFStep(WorkFlowTransactionRequest rm);

    Task<WorkFlowStepResponse> GetNextWFStep(
        WorkFlowTransactionRequest rm,
        string referenceId,
        bool includePendingToList
    );

    Task<List<WorkFlowStepPendingToResponse>> GetWFStepPendingToListAsync(
        WorkFlowStep wfStep,
        string referenceId,
        ActionGroupFilterModel filter = null
    );
}
