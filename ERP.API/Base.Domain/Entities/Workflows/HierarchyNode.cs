using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Workflows;

public class HierarchyNode : OrganizationalEntityBase
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; }

    public HierarchyGroupEnum HierarchyGroup { get; set; }

    public string? ParentId { get; set; }

    [ForeignKey(nameof(ParentId))]
    public HierarchyNode Parent { get; set; }
}
