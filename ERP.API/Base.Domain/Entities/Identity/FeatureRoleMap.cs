using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class FeatureRoleMap : EntityBase
{
    public string RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public AppRole Role { get; set; }

    public string FeatureId { get; set; }

    [ForeignKey(nameof(FeatureId))]
    public AppFeature Feature { get; set; }
}
