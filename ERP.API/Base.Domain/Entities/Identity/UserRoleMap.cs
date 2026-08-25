using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Base.Domain.Entities.Identity;

public class UserRoleMap : IdentityUserRole<string>
{
    [ForeignKey(nameof(UserId))]
    public virtual AppUser User { get; set; }

    [ForeignKey(nameof(RoleId))]
    public virtual AppRole Role { get; set; }
}
