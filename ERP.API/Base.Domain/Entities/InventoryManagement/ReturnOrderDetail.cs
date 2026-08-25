using Base.Domain.Entities.Base;
using Base.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.InventoryManagement;

public class ReturnOrderDetail : AuditableEntityBase
{
    public string ReturnOrderId { get; set; }
    [ForeignKey(nameof(ReturnOrderId))]
    public virtual ReturnOrder ReturnOrder { get; set; }

    public string SalesOrderDetailId { get; set; }
    [ForeignKey(nameof(SalesOrderDetailId))]
    public virtual SalesOrderDetail SalesOrderDetail { get; set; }

    public string ProductId { get; set; }
    [ForeignKey(nameof(ProductId))]
    public virtual Product Product { get; set; }

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }

    public decimal? UnitVAT { get; set; }
    public decimal TotalVAT { get; set; }

    public ProductCondition Condition { get; set; }
    public bool ReturnToInventory { get; set; }
}
