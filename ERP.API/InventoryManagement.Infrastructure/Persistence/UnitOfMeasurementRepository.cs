using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class UnitOfMeasurementRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<UnitOfMeasurement>(dbContext), IUnitOfMeasurementRepository
{
    #region Methods
    public async Task<bool> BeAnExistingUnitOfMeasurement(string measurementName)
    {
        return await applicationDbContext.UnitOfMeasurements.AnyAsync(x =>
            x.MeasurementName == measurementName
        );
    }

    public async Task<UnitOfMeasurement> CreateUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var unitOfMeasurementEntity = new UnitOfMeasurement
        {
            SequenceId = unitOfMeasurement.SequenceId,
            MeasurementName = unitOfMeasurement.MeasurementName,
            Description = unitOfMeasurement.Description,
            IsActive = unitOfMeasurement.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow,
        };
        await InsertAsync(unitOfMeasurementEntity);
        return unitOfMeasurement;
    }

    public async Task<(long Count, UnitOfMeasurement[] unitOfMeasurements)> GetUnitOfMeasurements(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<UnitOfMeasurement, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.MeasurementName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var unitOfMeasurements = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize
        );

        return (
            count,
            unitOfMeasurements is not null
                ? unitOfMeasurements.ToArray()
                : Array.Empty<UnitOfMeasurement>()
        );
    }

    public async Task<bool> IsSequenceIdExisting(int? sequenceId)
    {
        return await applicationDbContext.UnitOfMeasurements.AnyAsync(x =>
            x.SequenceId == sequenceId
        );
    }

    public async Task<UnitOfMeasurement> UpdateUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        var unitOfMeasurementEntity = await applicationDbContext.UnitOfMeasurements.FirstOrDefaultAsync(a =>
                a.Id == unitOfMeasurement.Id
            );
        if (unitOfMeasurementEntity != null)
        {
            unitOfMeasurementEntity.SequenceId = unitOfMeasurement.SequenceId;
            unitOfMeasurementEntity.MeasurementName = unitOfMeasurement.MeasurementName;
            unitOfMeasurementEntity.Description = unitOfMeasurement.Description;
            unitOfMeasurementEntity.IsActive = unitOfMeasurement.IsActive;
            unitOfMeasurementEntity.ModifiedDate = DateTime.UtcNow;
            unitOfMeasurementEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(unitOfMeasurementEntity);
            return unitOfMeasurementEntity;
        }
        return null;
    }

    #endregion
}
