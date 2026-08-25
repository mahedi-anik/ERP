using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Stock;

public class GetAllStocksByBranchQuery : IRequest<List<StockAvailabilityResponse>>
{
    public string BranchId { get; set; }
}
