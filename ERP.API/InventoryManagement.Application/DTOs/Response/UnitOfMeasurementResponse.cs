namespace InventoryManagement.Application.DTOs.Response;

public class UnitOfMeasurementResponse
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? MeasurementName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
