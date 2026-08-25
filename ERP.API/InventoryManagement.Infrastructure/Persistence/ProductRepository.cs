using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class ProductRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Product>(dbContext), IProductRepository
{
    #region Methods
    public async Task<bool> BeAnExistingProduct(string branchId, string productName)
    {
        return await applicationDbContext.Products.AnyAsync(x =>
            x.BranchId == branchId &&
            x.ProductName == productName
        );
    }

    public async Task<Product> CreateProduct(Product product)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var productEntity = new Product
        {
            BranchId = product.BranchId,
            ProductBrandId = product.ProductBrandId,
            ProductCategoryId = product.ProductCategoryId,
            TransactionHeadId = product.TransactionHeadId,
            UnitMeasurementId = product.UnitMeasurementId,
            ProductName = product.ProductName,
            ShortName = product.ShortName,
            Code = product.Code,
            BuyingPrice = product.BuyingPrice,
            SellingPrice = product.SellingPrice,
            VAT = product.VAT,
            Description = product.Description,
            IsActive = product.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(productEntity);
        return product;
    }

    public async Task<(long Count, Product[] products)> GetProducts(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Product, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.ProductName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
                    .AsNoTracking()
                    .Include(i => i.Branch)
                    .Include(i => i.TransactionHead)
                    .Include(i => i.ProductBrand)
                    .Include(i => i.ProductCategory)
                    .Include(i => i.UnitOfMeasurement)
                    .AsQueryable();

        var products = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            products is not null
                ? products.ToArray()
                : Array.Empty<Product>()
        );
    }

    public async Task<(long Count, Product[] products)> GetProductsByCategory(string branchId, string categoryId)
    {
        Expression<Func<Product, bool>> filter = f =>
            f.BranchId == branchId
            && f.ProductCategoryId == categoryId;

        var count = await CountAsync(filter);

        var products = await FilterAsync(filter);

        return (
            count,
            products is not null
                ? products.ToArray()
                : Array.Empty<Product>()
        );
    }

    public async Task<Product> UpdateProduct(Product product)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var productEntity = await applicationDbContext.Products.FirstOrDefaultAsync(a =>
                a.Id == product.Id
            );
        if (productEntity != null)
        {
            productEntity.BranchId = product.BranchId;
            productEntity.TransactionHeadId = product.TransactionHeadId;
            productEntity.ProductCategoryId = product.ProductCategoryId;
            productEntity.ProductBrandId = product.ProductBrandId;
            productEntity.UnitMeasurementId = product.UnitMeasurementId;
            productEntity.ProductName = product.ProductName;
            productEntity.ShortName = product.ShortName;
            productEntity.Code = product.Code;
            productEntity.BuyingPrice = product.BuyingPrice;
            productEntity.SellingPrice = product.SellingPrice;
            productEntity.VAT = product.VAT;
            productEntity.Description = product.Description;
            productEntity.IsActive = product.IsActive;
            productEntity.ModifiedDate = DateTime.UtcNow;
            productEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(productEntity);
            return productEntity;
        }
        return null;
    }
    #endregion
}
