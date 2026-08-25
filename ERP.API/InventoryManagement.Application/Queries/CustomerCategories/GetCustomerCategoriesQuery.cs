using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.CustomerCategories;

public class GetCustomerCategoriesQuery : GenericDetailsPaginatedQueryBase<CustomerCategoryResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
