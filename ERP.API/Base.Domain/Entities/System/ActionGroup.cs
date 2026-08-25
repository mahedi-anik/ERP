using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.System;

public class ActionGroup : OrganizationalEntityBase
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; }

    [Required]
    [Column(TypeName = "SMALLINT")]
    public ApprovalEntityType EntityType { get; set; }

    [Required]
    [StringLength(400)]
    public string Entities { get; set; }
}

public class ActionGroupFilterModel
{
    public int DistributorId { get; set; }

    public int BrandId { get; set; }
}
