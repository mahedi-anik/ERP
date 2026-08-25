using Base.Domain.Entities.Interface;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Base.Domain.Entities.Identity;

public class AppRole : IdentityRole<string>, IOrganizationalEntityBase
{
    public AppRole()
    {
        Id = Guid.NewGuid().ToString();
    }

    [Required]
    public string OrganizationId { get; set; } = string.Empty;

    [ForeignKey(nameof(OrganizationId))]
    public Organization Organization { get; set; }

    [Required]
    public string CreatedBy { get; set; }

    //[ForeignKey(nameof(ParentModuleId))]
    //public User CreatedByUser { get; set; }

    [Required]
    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    [Required]
    public bool IsActive { get; set; }

    public virtual ICollection<UserRoleMap> UserRoleMaps { get; set; } = [];

    public virtual ICollection<FeatureRoleMap> FeatureRoleMaps { get; set; } = [];
}
