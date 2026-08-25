using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.ProductCategories;

public class GetProductCategoryQuery : IRequest<QueryRecordResponse<ProductCategoryResponse>>
{
    public string Id { get; set; }
}
