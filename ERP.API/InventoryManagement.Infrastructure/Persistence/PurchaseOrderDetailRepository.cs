using Application.DataModel.Context;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Infrastructure.Persistence;

public class PurchaseOrderDetailRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<PurchaseOrderDetail>(dbContext), IPurchaseOrderDetailRepository
{
}
