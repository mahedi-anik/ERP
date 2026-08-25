using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IProductCategoryRepository : IBaseRepository<ProductCategory>
{
    Task<ProductCategory> CreateProductCategory(ProductCategory productCategory);
    Task<(long Count, ProductCategory[] productCategories)> GetProductCategories(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<ProductCategory> UpdateProductCategory(ProductCategory productCategory);
    Task<bool> BeAnExistingProductCategory(string categoryName);
    Task<bool> IsSequenceIdExisting(int? sequenceId);
}
