using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetAvailableStockReportValidator : AbstractValidator<GetAvailableStockReportQuery>
{
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<PurchaseOrder> _purchaseOrderRepository;
    private readonly IBaseRepository<SalesOrder> _salesOrderRepository;
    private readonly IBaseRepository<ReturnOrder> _returnOrderRepository;

    public GetAvailableStockReportValidator(
        IBaseRepository<Branch> branchRepository,
        IBaseRepository<PurchaseOrder> purchaseOrderRepository,
        IBaseRepository<SalesOrder> salesOrderRepository,
        IBaseRepository<ReturnOrder> returnOrderRepository)
    {
        _branchRepository = branchRepository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _salesOrderRepository = salesOrderRepository;
        _returnOrderRepository = returnOrderRepository;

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

        RuleFor(x => x)
            .MustAsync(ValidateDataExists)
            .WithMessage("No stock found for the selected branch");
    }

    private async Task<bool> ValidateDataExists(GetAvailableStockReportQuery query, CancellationToken cancellationToken)
    {
        // Check if there's any purchase, sale, or return for this branch
        var hasPurchases = await _purchaseOrderRepository
            .GetAsQueryable()
            .AnyAsync(po => po.BranchId == query.BranchId, cancellationToken);

        return hasPurchases;
    }
}