using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Stock;

public class GetStockAvailabilityQuery : IRequest<StockAvailabilityResponse>
{
    public string ProductId { get; set; }
    public string BranchId { get; set; }
}
