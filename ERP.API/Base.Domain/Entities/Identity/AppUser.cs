using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Interface;
using Base.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Base.Domain.Entities.Identity;

public class AppUser : IdentityUser<string>, IOrganizationalEntityBase
{
    public AppUser()
    {
        Id = Guid.NewGuid().ToString();
    }

    public string FirstName { get; set; }

    public string LastName { get; set; }

    public string DisplayName { get; set; }

    //public string Password { get; set; } = string.Empty;

    public string? ProfileImageUrl { get; set; }

    //public Address[] Addresses { get; set; } = new Address[] { };

    //public string[] MetaTags { get; set; } = new string[] { };

    public UserTypeEnum UserType { get; set; } = UserTypeEnum.User;

    public bool IsActive { get; set; }

    [Required]
    public string CreatedBy { get; set; }

    //[ForeignKey(nameof(ParentModuleId))]
    //public User CreatedByUser { get; set; }

    [Required]
    public DateTime CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    [Required]
    public string OrganizationId { get; set; } = string.Empty;

    [ForeignKey(nameof(OrganizationId))]
    public Organization Organization { get; set; }

    public virtual List<UserRoleMap> UserRoles { get; set; }
}
