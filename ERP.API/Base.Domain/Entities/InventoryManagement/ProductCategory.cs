using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.InventoryManagement;

public class ProductCategory : AuditableEntityBase
{
    public int? SequenceId { get; set; }
    public string? CategoryName { get; set; }
    public string? Description { get; set; }
}
