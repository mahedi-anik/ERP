using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IPurchaseOrderRepository : IBaseRepository<PurchaseOrder>
{
    Task<PurchaseOrder> CreatePurchaseOrder(PurchaseOrder purchaseOrder);
    Task<(long Count, PurchaseOrder[] purchaseOrders)> GetPurchaseOrders(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<PurchaseOrder> UpdatePurchaseOrder(PurchaseOrder purchaseOrder);
    Task<(long Count, PurchaseOrder[] purchaseOrders)> GetPurchaseOrdersByBranch(string branchId);
}
