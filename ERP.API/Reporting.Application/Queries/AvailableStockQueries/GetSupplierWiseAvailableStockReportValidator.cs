using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetSupplierWiseAvailableStockReportValidator : AbstractValidator<GetSupplierWiseAvailableStockReportQuery>
{
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<Supplier> _supplierRepository;
    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository;

    public GetSupplierWiseAvailableStockReportValidator(
        IBaseRepository<Branch> branchRepository,
        IBaseRepository<Supplier> supplierRepository,
        IBaseRepository<PurchaseOrder> purchaseOrderRepository)
    {
        _branchRepository = branchRepository;
        _supplierRepository = supplierRepository;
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

        RuleFor(x => x.SupplierId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .WithMessage("Supplier is required")
            .MustAsync(async (supplierId, _) =>
            {
                return await _supplierRepository.ExistAsync(x => x.Id == supplierId);
            })
            .WithMessage("Invalid supplier id provided, please select a valid one.");

        RuleFor(x => x)
            .MustAsync(ValidateDataExists)
            .WithMessage("No stock found for the selected branch and supplier");
    }

    private async Task<bool> ValidateDataExists(GetSupplierWiseAvailableStockReportQuery query, CancellationToken cancellationToken)
    {
        var hasPurchases = await _purchaseOrderRepository
            .GetAsQueryable()
            .AnyAsync(po => po.BranchId == query.BranchId && po.SupplierId == query.SupplierId, cancellationToken);

        return hasPurchases;
    }
}
