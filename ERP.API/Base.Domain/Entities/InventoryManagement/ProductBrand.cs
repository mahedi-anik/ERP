using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.InventoryManagement;

public class ProductBrand : AuditableEntityBase
{
    public int? SequenceId { get; set; }
    public string? BrandName { get; set; }
    public string? Description { get; set; }
}
