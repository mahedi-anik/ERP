using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Accounting;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;

namespace Base.Domain.Entities.InventoryManagement;

public class Product : AuditableEntityBase
{
    public string? BranchId { get; set; }

    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? ProductCategoryId { get; set; }

    [ForeignKey(nameof(ProductCategoryId))]
    public virtual ProductCategory? ProductCategory { get; set; }
    public string? ProductName { get; set; }
    public string? ProductBrandId { get; set; }

    [ForeignKey(nameof(ProductBrandId))]
    public virtual ProductBrand? ProductBrand { get; set; }
    public string? UnitMeasurementId { get; set; }

    [ForeignKey(nameof(UnitMeasurementId))]
    public virtual UnitOfMeasurement? UnitOfMeasurement { get; set; }
    public string? TransactionHeadId { get; set; }

    [ForeignKey(nameof(TransactionHeadId))]
    public virtual TransactionHead? TransactionHead { get; set; }
    public string? ShortName { get; set; }
    public string? Code { get; set; }
    public string? ImageURL { get; set; }
    public decimal BuyingPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal VAT { get; set; }
    public string? Description { get; set; }
}
