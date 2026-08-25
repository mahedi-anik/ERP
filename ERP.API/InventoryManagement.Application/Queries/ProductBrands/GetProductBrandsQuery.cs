using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.ProductBrands;

public class GetProductBrandsQuery : GenericDetailsPaginatedQueryBase<ProductBrandResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
