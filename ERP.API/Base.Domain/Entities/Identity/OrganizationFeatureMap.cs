using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class OrganizationFeatureMap : EntityBase
{
    public string OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public Organization Organization { get; set; }

    public string FeatureId { get; set; }

    [ForeignKey(nameof(FeatureId))]
    public AppFeature Feature { get; set; }
}
