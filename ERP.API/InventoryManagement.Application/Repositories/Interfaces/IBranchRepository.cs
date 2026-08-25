using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IBranchRepository : IBaseRepository<Branch>
{
    Task<Branch> CreateBranch(Branch branch);
    Task<(long Count, Branch[] branches)> GetBranches(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Branch> UpdateBranch(Branch branch);
    Task<bool> BeAnExistingBranch(string branchName);
    Task<bool> IsSequenceIdExisting(int? sequenceId);
}
