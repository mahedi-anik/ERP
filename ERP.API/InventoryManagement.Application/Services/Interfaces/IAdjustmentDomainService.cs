using InventoryManagement.Application.Commands.Transactions.Adjustments;

namespace InventoryManagement.Application.Services.Interfaces;

public interface IAdjustmentDomainService
{
    Task<Adjustment> AddAdjustment(AddAdjustmentCommand command);

    Task<Adjustment> UpdateAdjustment(UpdateAdjustmentCommand command);
}
