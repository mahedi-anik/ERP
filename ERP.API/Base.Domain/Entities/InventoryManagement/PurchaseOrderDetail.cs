using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.InventoryManagement;

public class PurchaseOrderDetail : AuditableEntityBase
{
    public string? PurchaseOrderId { get; set; }

    [ForeignKey(nameof(PurchaseOrderId))]
    public virtual PurchaseOrder? PurchaseOrder { get; set; }
    public string ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? TotalPrice { get; set; }
    public decimal? UnitVAT { get; set; }
    public decimal? TotalVAT { get; set; }
}
