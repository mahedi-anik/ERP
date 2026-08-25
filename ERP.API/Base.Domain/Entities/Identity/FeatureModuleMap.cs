using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class FeatureModuleMap : EntityBase
{
    [Required]
    public string FeatureId { get; set; }
    [ForeignKey(nameof(FeatureId))]
    public AppFeature Feature { get; set; }

    [Required]
    public string ModuleId { get; set; }
    [ForeignKey(nameof(ModuleId))]
    public AppModule Module { get; set; }
}
