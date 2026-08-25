using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.InventoryManagement;

public class PurchaseOrder : AuditableEntityBase
{
    public string? BranchId { get; set; }
    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? ChallanNo { get; set; }
    public string SupplierId { get; set; }
    [ForeignKey(nameof(SupplierId))]
    public virtual Supplier? Supplier { get; set; }
    public string WarehouseId { get; set; }
    [ForeignKey(nameof(WarehouseId))]
    public virtual Warehouse? Warehouse { get; set; }
    public string? PurchaseType { get; set; }
    public string? LCNo { get; set; }
    public string? SupplierInvoiceNo { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? TransactionVoucherId { get; set; }
    public DateTime? ExpectedArrivalDate { get; set; }
    public virtual ICollection<PurchaseOrderDetail>? PurchaseOrderDetails { get; set; }
}
