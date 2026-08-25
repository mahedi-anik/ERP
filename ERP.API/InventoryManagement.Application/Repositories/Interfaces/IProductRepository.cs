using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IProductRepository : IBaseRepository<Product>
{
    Task<Product> CreateProduct(Product product);
    Task<(long Count, Product[] products)> GetProducts(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<Product> UpdateProduct(Product product);
    Task<bool> BeAnExistingProduct(string branchId, string productName);
    Task<(long Count, Product[] products)> GetProductsByCategory(string branchId, string categoryId);
}
