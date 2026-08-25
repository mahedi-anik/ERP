using Base.Application.DTOs;
using Base.Application.DTOs.Requests;
using Base.Domain.Entities.Workflows;

namespace Base.Application.Repositories.Interfaces;

public interface IWorkFlowTranRepository : IBaseRepository<WorkFlowTransaction>
{
    Task<List<WorkFlowTransactionDTO>> GetWFTranHistoryAsync(WorkFlowTransactionRequest rm);

    Task SaveWFTransactionAsync(List<WorkFlowTransaction> items);
}
