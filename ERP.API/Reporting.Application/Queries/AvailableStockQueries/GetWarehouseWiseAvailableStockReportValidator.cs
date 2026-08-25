using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetWarehouseWiseAvailableStockReportValidator : AbstractValidator<GetWarehouseWiseAvailableStockReportQuery>
{
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository;
    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository;

    public GetWarehouseWiseAvailableStockReportValidator(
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
            .NotNull()
            .NotEmpty()
            .WithMessage("Warehouse is required")
            .MustAsync(async (warehouseId, _) =>
            {
                return await _warehouseRepository.ExistAsync(x => x.Id == warehouseId);
            })
            .WithMessage("Invalid warehouse id provided, please select a valid one.");

        RuleFor(x => x)
            .MustAsync(ValidateDataExists)
            .WithMessage("No stock found for the selected branch and warehouse");
    }

    private async Task<bool> ValidateDataExists(GetWarehouseWiseAvailableStockReportQuery query, CancellationToken cancellationToken)
    {
        var hasPurchases = await _purchaseOrderRepository
            .GetAsQueryable()
            .AnyAsync(po => po.BranchId == query.BranchId && po.WarehouseId == query.WarehouseId, cancellationToken);

        return hasPurchases;
    }
}
