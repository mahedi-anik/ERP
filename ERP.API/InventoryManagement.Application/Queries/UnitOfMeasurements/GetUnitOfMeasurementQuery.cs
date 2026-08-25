using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.UnitOfMeasurements;

public class GetUnitOfMeasurementQuery : IRequest<QueryRecordResponse<UnitOfMeasurementResponse>>
{
    public string Id { get; set; }
}
