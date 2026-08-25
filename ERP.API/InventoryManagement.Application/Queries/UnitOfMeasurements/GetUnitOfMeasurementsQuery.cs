using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.UnitOfMeasurements;

public class GetUnitOfMeasurementsQuery : GenericDetailsPaginatedQueryBase<UnitOfMeasurementResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
