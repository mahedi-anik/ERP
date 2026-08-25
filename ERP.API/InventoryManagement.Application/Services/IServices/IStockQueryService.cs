using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Services.IServices;

public interface IStockQueryService
{
    Task<StockAvailabilityResponse> GetStockAvailability(string productId, string branchId);
    Task<List<StockAvailabilityResponse>> GetAllStocksByBranch(string branchId);
    Task<List<StockAvailabilityResponse>> GetLowStockProducts(string branchId, int threshold = 10);
    Task<Dictionary<string, decimal>> GetProductStockBySupplier(string productId, string branchId);
    Task<bool> ValidateStockForSalesOrder(string productId, string branchId, string warehouseId, int requestedQuantity);
}

