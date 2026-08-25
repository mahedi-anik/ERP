using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.ProductCategories;

public class GetProductCategoriesQuery : GenericDetailsPaginatedQueryBase<ProductCategoryResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
