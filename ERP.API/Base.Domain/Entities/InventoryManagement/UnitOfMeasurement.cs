using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.InventoryManagement;

public class UnitOfMeasurement : AuditableEntityBase
{
    public int? SequenceId { get; set; }
    public string? MeasurementName { get; set; }
    public string? Description { get; set; }
}
