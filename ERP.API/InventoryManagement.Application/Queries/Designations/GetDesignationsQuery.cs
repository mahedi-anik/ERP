using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationsQuery : GenericDetailsPaginatedQueryBase<DesignationResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
