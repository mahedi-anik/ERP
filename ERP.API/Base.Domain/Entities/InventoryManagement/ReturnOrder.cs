using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.CRM;
using Base.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.InventoryManagement;

public class ReturnOrder : AuditableEntityBase
{
    public string? BranchId { get; set; }
    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? WarehouseId { get; set; }
    [ForeignKey(nameof(WarehouseId))]
    public virtual Warehouse Warehouse { get; set; }

    public string ReturnNo { get; set; }
    public DateTime ReturnDate { get; set; }
    public ReturnOrderStatus Status { get; set; }

    public string SalesOrderId { get; set; }
    [ForeignKey(nameof(SalesOrderId))]
    public virtual SalesOrder SalesOrder { get; set; }

    public string CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public virtual Customer Customer { get; set; }

    //public string? TransactionVoucherId { get; set; }
    //[ForeignKey(nameof(TransactionVoucherId))]
    //public virtual TransactionVoucher? TransactionVoucher { get; set; }

    public string Reason { get; set; }
    public string? Remarks { get; set; }

    public decimal TotalRefundAmount { get; set; }
    public decimal TotalTaxRefund { get; set; }

    public virtual ICollection<ReturnOrderDetail> ReturnOrderDetails { get; set; }
}
