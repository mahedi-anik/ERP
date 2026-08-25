using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;

namespace InventoryManagement.Application.Repositories.Interfaces;

public interface IUnitOfMeasurementRepository : IBaseRepository<UnitOfMeasurement>
{
    Task<UnitOfMeasurement> CreateUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement);
    Task<(long Count, UnitOfMeasurement[] unitOfMeasurements)> GetUnitOfMeasurements(
        string searchTerm,
        int pageIndex,
        int pageSize
    );
    Task<UnitOfMeasurement> UpdateUnitOfMeasurement(UnitOfMeasurement unitOfMeasurement);
    Task<bool> BeAnExistingUnitOfMeasurement(string measurementName);
    Task<bool> IsSequenceIdExisting(int? sequenceId);
}
