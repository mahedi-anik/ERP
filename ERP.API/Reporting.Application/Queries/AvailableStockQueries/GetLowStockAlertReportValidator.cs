using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetLowStockAlertReportValidator : AbstractValidator<GetLowStockAlertReportQuery>
{
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository;
    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository;

    public GetLowStockAlertReportValidator(
        IBaseRepository<Branch> branchRepository,
        IBaseRepository<Warehouse> warehouseRepository,
        IBaseRepository<PurchaseOrder> purchaseOrderRepository)
    {
        _branchRepository = branchRepository;
        _warehouseRepository = warehouseRepository;
        _purchaseOrderRepository = purchaseOrderRepository;

        RuleFor(x => x.BranchId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .WithMessage("Branch is required")
            .MustAsync(async (branchId, _) =>
            {
                return await _branchRepository.ExistAsync(x => x.Id == branchId);
            })
            .WithMessage("Invalid branch id provided, please select a valid one.");

        RuleFor(x => x.WarehouseId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(async (warehouseId, _) =>
            {
                if (string.IsNullOrEmpty(warehouseId))
                    return true;
                return await _warehouseRepository.ExistAsync(x => x.Id == warehouseId);
            })
            .WithMessage("Invalid warehouse id provided, please select a valid one.");
    }
}
