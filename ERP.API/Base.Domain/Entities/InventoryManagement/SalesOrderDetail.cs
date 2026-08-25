using Base.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.InventoryManagement;

public class SalesOrderDetail : AuditableEntityBase
{
    public string SalesOrderId { get; set; }
    [ForeignKey(nameof(SalesOrderId))]
    public virtual SalesOrder? SalesOrder { get; set; }
    public string SupplierId { get; set; }
    [ForeignKey(nameof(SupplierId))]
    public virtual Supplier? Supplier { get; set; }
    public string WareHouseId { get; set; }
    [ForeignKey(nameof(WareHouseId))]
    public virtual Warehouse? Warehouse { get; set; }
    public string ProductId { get; set; }
    [ForeignKey(nameof(ProductId))]
    public virtual Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal? UnitVAT { get; set; }
    public decimal TotalVAT { get; set; }
}
