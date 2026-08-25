using Base.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.Company;

public class Branch : AuditableEntityBase
{
    public int? SequenceId { get; set; }
    public string? CompanyId { get; set; }
    [ForeignKey(nameof(CompanyId))]
    public virtual Company Company { get; set; }
    public string? BranchName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? OptionalPhoneNumber { get; set; }
    public string? Email { get; set; }
}
