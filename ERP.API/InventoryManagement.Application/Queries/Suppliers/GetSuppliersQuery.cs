using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Suppliers;

public class GetSuppliersQuery : GenericDetailsPaginatedQueryBase<SupplierResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
