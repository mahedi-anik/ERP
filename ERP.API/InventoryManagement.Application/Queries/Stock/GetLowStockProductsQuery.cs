using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Stock;

public class GetLowStockProductsQuery : IRequest<List<StockAvailabilityResponse>>
{
    public string BranchId { get; set; }
    public int Threshold { get; set; } = 10;
}
