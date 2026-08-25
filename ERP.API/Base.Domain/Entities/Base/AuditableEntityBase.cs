using System.ComponentModel.DataAnnotations;
using Base.Domain.Entities.Interface;

namespace Base.Domain.Entities.Base;

public class AuditableEntityBase : EntityBase, IAuditableEntityBase
{
    public AuditableEntityBase()
    {
        CreatedDate = DateTime.Now;
        IsActive = true;
    }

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
}
