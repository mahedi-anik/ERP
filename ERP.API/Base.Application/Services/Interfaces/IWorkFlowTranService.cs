using Base.Application.DTOs;
using Base.Application.DTOs.Requests;
using Base.Domain.Entities.Workflows;

namespace Base.Application.Services.Interfaces;

public interface IWorkFlowTranService
{
    Task<List<WorkFlowStatus>> GetWFStatusesAsync(string moduleId, string? subModuleId);

    Task<WorkFlowTransaction> GetWFTransactionPendingToUser(WorkFlowTransactionRequest rm);

    Task<List<WorkFlowTransaction>> GetWFTransactionPendingToStep(WorkFlowTransactionRequest rm);

    Task<List<WorkFlowTransactionDTO>> GetWFTranHistoryAsync(WorkFlowTransactionRequest rm);

    Task<string> DoWorkFlowTransaction<T>(T command)
        where T : WorkFlowTranBaseCommand;

    Task PerformNotificationActions<T>(T rm1, int? statusId)
        where T : WorkFlowTranBaseCommand;
}
