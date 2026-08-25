using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.ProductBrands;

public class GetProductBrandQuery : IRequest<QueryRecordResponse<ProductBrandResponse>>
{
    public string Id { get; set; }
}
