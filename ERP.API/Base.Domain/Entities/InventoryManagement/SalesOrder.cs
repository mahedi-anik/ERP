using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.CRM;
using Base.Domain.Entities.HRM;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.InventoryManagement;

public class SalesOrder : AuditableEntityBase
{
    public string? BranchId { get; set; }
    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? InvoiceNo { get; set; }
    public string CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public virtual Customer? Customer { get; set; }
    public string EmployeeId { get; set; }
    [ForeignKey(nameof(EmployeeId))]
    public virtual Employee? Employee { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalDiscount { get; set; }
    public string? TransactionVoucherId { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime? LastPaymentDate { get; set; }
    public virtual ICollection<SalesOrderDetail>? SalesOrderDetails { get; set; }
}
