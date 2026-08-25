using Base.Domain.Entities.Workflows;

namespace Base.Application.Repositories.Interfaces;

public interface IApprovalHierarchyRepository : IBaseRepository<ApprovalHierarchy>
{
    Task<List<ApprovalHierarchyUsers>> GetApprovalHierarchyUsersAsync(
        string? hierarchyGroup,
        string hierarchyNodeId,
        string relativeHierarchyNodeId,
        string referenceId,
        string currentUserId
    );
}
