using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Identity;

public class AppModule : AuditableEntityBase
{
    [Required]
    public ModuleTypeEnum ModuleType { get; set; }

    [StringLength(200)]
    public string Title { get; set; }

    [StringLength(200)]
    public string Path { get; set; }

    public string? ParentModuleId { get; set; }

    [ForeignKey(nameof(ParentModuleId))]
    public AppModule ParentModule { get; set; }

    [Required]
    public bool IsMenuItem { get; set; } = true;

    //[Required]
    //public bool HasQueryParam { get; set; } = false;

    [StringLength(40)]
    public string? Icon { get; set; }

    [StringLength(40)]
    public string? IconType { get; set; }

    [Required]
    public short Order { get; set; }

    //public virtual ICollection<RolePermission> RolePermissions { get; set; }

    public virtual ICollection<FeatureModuleMap> ModuleFeatures { get; set; }

    public virtual ICollection<AppModule> ChildModules { get; set; }
}
