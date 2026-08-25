using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductQuery : IRequest<QueryRecordResponse<ProductResponse>>
{
    public string Id { get; set; }
}
