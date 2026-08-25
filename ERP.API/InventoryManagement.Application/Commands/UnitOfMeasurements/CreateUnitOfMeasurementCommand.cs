using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.UnitOfMeasurements;

public class CreateUnitOfMeasurementCommand : IRequest<ServiceResponse>
{
    public int? SequenceId { get; set; }
    public string? MeasurementName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
