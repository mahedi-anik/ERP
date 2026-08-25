using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface ISalesOrderRepository : IBaseRepository<SalesOrder>
{
    Task<SalesOrder> CreateSalesOrder(SalesOrder salesOrder);
    Task<(long Count, SalesOrder[] salesOrders)> GetSalesOrders(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<SalesOrder> UpdateSalesOrder(SalesOrder salesOrder);
    Task<(long Count, SalesOrder[] salesOrders)> GetSalesOrdersByBranch(string branchId);
}
