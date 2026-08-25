using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IProductBrandRepository : IBaseRepository<ProductBrand>
{
    Task<ProductBrand> CreateProductBrand(ProductBrand productBrand);
    Task<(long Count, ProductBrand[] productBrands)> GetProductBrands(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<ProductBrand> UpdateProductBrand(ProductBrand productBrand);
    Task<bool> BeAnExistingProductBrand(string brandName);
    Task<bool> IsSequenceIdExisting(int? sequenceId);
}
