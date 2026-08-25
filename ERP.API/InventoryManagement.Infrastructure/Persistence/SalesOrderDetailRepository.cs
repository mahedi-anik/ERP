using Application.DataModel.Context;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Infrastructure.Persistence;

public class SalesOrderDetailRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<SalesOrderDetail>(dbContext), ISalesOrderDetailRepository
{
}
