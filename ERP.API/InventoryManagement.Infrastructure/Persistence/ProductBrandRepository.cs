using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class ProductBrandRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<ProductBrand>(dbContext), IProductBrandRepository
{
    #region Methods
    public async Task<bool> BeAnExistingProductBrand(string brandName)
    {
        return await applicationDbContext.ProductBrands.AnyAsync(x =>
            x.BrandName == brandName
        );
    }

    public async Task<ProductBrand> CreateProductBrand(ProductBrand productBrand)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var productBrandEntity = new ProductBrand
        {
            SequenceId = productBrand.SequenceId,
            BrandName = productBrand.BrandName,
            Description = productBrand.Description,
            IsActive = productBrand.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(productBrandEntity);
        return productBrand;
    }

    public async Task<(long Count, ProductBrand[] productBrands)> GetProductBrands(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<ProductBrand, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.BrandName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var productBrands = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            productBrands is not null
                ? productBrands.ToArray()
                : Array.Empty<ProductBrand>()
        );
    }

    public async Task<bool> IsSequenceIdExisting(int? sequenceId)
    {
        return await applicationDbContext.ProductBrands.AnyAsync(x =>
            x.SequenceId == sequenceId
        );
    }

    public async Task<ProductBrand> UpdateProductBrand(ProductBrand productBrand)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var productBrandEntity = await applicationDbContext.ProductBrands.FirstOrDefaultAsync(a =>
                a.Id == productBrand.Id
            );
        if (productBrandEntity != null)
        {
            productBrandEntity.SequenceId = productBrand.SequenceId;
            productBrandEntity.BrandName = productBrand.BrandName;
            productBrandEntity.Description = productBrand.Description;
            productBrandEntity.IsActive = productBrand.IsActive;
            productBrandEntity.ModifiedDate = DateTime.UtcNow;
            productBrandEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(productBrandEntity);
            return productBrandEntity;
        }
        return null;
    }
    #endregion
}
