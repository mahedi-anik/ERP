using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Workflows;

public class ApprovalHierarchy : OrganizationalEntityBase
{
    public string NodeId { get; set; }

    [ForeignKey(nameof(NodeId))]
    public HierarchyNode Node { get; set; }

    [Column(TypeName = "NVARCHAR(256)")]
    public string ReferenceId { get; set; }

    [Required]
    [Column(TypeName = "SMALLINT")]
    public ApprovalEntityType EntityType { get; set; }

    [Required]
    [Column(TypeName = "NVARCHAR(256)")]
    public string EntityId { get; set; }
}
