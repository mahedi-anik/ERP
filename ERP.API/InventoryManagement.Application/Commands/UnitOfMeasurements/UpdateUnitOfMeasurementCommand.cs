using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.UnitOfMeasurements;

public class UpdateUnitOfMeasurementCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? MeasurementName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
