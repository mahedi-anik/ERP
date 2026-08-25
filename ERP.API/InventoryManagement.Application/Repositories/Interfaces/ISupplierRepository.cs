using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface ISupplierRepository : IBaseRepository<Supplier>
{
    Task<Supplier> CreateSupplier(Supplier supplier);
    Task<(long Count, Supplier[] suppliers)> GetSuppliers(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Supplier> UpdateSupplier(Supplier supplier);
    Task<bool> BeAnExistingSupplier(string branchId, string supplierName);
}
