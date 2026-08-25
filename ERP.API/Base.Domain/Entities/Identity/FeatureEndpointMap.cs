using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class FeatureEndpointMap : EntityBase
{
    public string FeatureId { get; set; }

    [ForeignKey(nameof(FeatureId))]
    public AppFeature Feature { get; set; }

    public string Controller { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty;

    public string ResourcePath { get; set; } = string.Empty;
}
