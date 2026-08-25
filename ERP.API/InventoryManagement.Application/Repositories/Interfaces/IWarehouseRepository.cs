using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IWarehouseRepository : IBaseRepository<Warehouse>
{
    Task<Warehouse> CreateWarehouse(Warehouse warehouse);
    Task<(long Count, Warehouse[] warehouses)> GetWarehouses(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Warehouse> UpdateWarehouse(Warehouse warehouse);
    Task<bool> BeAnExistingWarehouse(string branchId, string warehouseName);
}
