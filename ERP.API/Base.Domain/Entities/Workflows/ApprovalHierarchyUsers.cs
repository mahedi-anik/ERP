using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Workflows;

public class ApprovalHierarchyUsers : EntityBase
{
    public string NodeId { get; set; }
    public string NodeName { get; set; }

    /// <summary>
    /// This can be NULL, DistributorId, DepartmentId...
    /// </summary>
    public string ReferenceId { get; set; }

    public ApprovalEntityType EntityType { get; set; }

    public string EntityId { get; set; }

    public string? ParentNodeId { get; set; }

    public int NodeLevel { get; set; }

    public string UserId { get; set; }
    public string UserName { get; set; }
}
