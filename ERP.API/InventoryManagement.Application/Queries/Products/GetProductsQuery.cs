using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductsQuery : GenericDetailsPaginatedQueryBase<ProductResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
