using Base.Domain.Entities.Accounting;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.CRM;

public class Customer : AuditableEntityBase
{
    public string? BranchId { get; set; }
    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? CustomerCategoryId { get; set; }
    [ForeignKey(nameof(CustomerCategoryId))]
    public virtual CustomerCategory? CustomerCategory { get; set; }
    public string? CustomerName { get; set; }
    public string? TransactionHeadId { get; set; }
    [ForeignKey(nameof(TransactionHeadId))]
    public virtual TransactionHead? TransactionHead { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public decimal CreditLimit { get; set; }
    public bool IsCreditHold { get; set; }
    public string? PrimaryContactName { get; set; }
    public string? PrimaryContactPhone { get; set; }
    public string? PrimaryContactEmail { get; set; }
}
