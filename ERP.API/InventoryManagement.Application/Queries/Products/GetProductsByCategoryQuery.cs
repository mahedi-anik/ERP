using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductsByCategoryQuery
    : QueryRequestBase<ProductResponse>
{
    public string BranchId { get; set; }
    public string CategoryId { get; set; }
}
