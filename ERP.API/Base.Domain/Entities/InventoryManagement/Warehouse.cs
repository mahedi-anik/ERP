using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.InventoryManagement;

public class Warehouse : AuditableEntityBase
{
    public string? BranchId { get; set; }
    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? WarehouseName { get; set; }
    public string? Location { get; set; }
    public string? ManagerName { get; set; }
    public string? ContactNumber { get; set; }
}
