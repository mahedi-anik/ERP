using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class ProductCategoryRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<ProductCategory>(dbContext), IProductCategoryRepository
{
    #region Methods
    public async Task<bool> BeAnExistingProductCategory(string categoryName)
    {
        return await applicationDbContext.ProductCategories.AnyAsync(x =>
            x.CategoryName == categoryName
        );
    }

    public async Task<ProductCategory> CreateProductCategory(ProductCategory productCategory)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var productCategoryEntity = new ProductCategory
        {
            SequenceId = productCategory.SequenceId,
            CategoryName = productCategory.CategoryName,
            Description = productCategory.Description,
            IsActive = productCategory.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(productCategoryEntity);
        return productCategory;
    }

    public async Task<(long Count, ProductCategory[] productCategories)> GetProductCategories(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<ProductCategory, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.CategoryName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var productCategories = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            productCategories is not null
                ? productCategories.ToArray()
                : Array.Empty<ProductCategory>()
        );
    }

    public async Task<bool> IsSequenceIdExisting(int? sequenceId)
    {
        return await applicationDbContext.ProductCategories.AnyAsync(x =>
            x.SequenceId == sequenceId
        );
    }

    public async Task<ProductCategory> UpdateProductCategory(ProductCategory productCategory)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var productCategoryEntity = await applicationDbContext.ProductCategories.FirstOrDefaultAsync(a =>
                a.Id == productCategory.Id
            );
        if (productCategoryEntity != null)
        {
            productCategoryEntity.SequenceId = productCategory.SequenceId;
            productCategoryEntity.CategoryName = productCategory.CategoryName;
            productCategoryEntity.Description = productCategory.Description;
            productCategoryEntity.IsActive = productCategory.IsActive;
            productCategoryEntity.ModifiedDate = DateTime.UtcNow;
            productCategoryEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(productCategoryEntity);
            return productCategoryEntity;
        }
        return null;
    }

    #endregion
}
