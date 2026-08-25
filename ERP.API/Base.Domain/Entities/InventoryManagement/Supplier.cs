using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Accounting;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;

namespace Base.Domain.Entities.InventoryManagement;

public class Supplier : AuditableEntityBase
{
    public string? BranchId { get; set; }

    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? TransactionHeadId { get; set; }

    [ForeignKey(nameof(TransactionHeadId))]
    public virtual TransactionHead? TransactionHead { get; set; }
    public string? SupplierName { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? ContactPersonName { get; set; }
    public string? ContactPersonMobile { get; set; }
    public string? Address { get; set; }
}
