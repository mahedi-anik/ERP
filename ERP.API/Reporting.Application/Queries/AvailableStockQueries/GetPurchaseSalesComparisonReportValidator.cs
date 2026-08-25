using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;

namespace Reporting.Application.Queries.AvailableStockQueries;

public class GetPurchaseSalesComparisonReportValidator : AbstractValidator<GetPurchaseSalesComparisonReportQuery>
{
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<Warehouse> _warehouseRepository;
    private readonly IBaseRepository<Product> _productRepository;

    public GetPurchaseSalesComparisonReportValidator(
        IBaseRepository<Branch> branchRepository,
        IBaseRepository<Warehouse> warehouseRepository,
        IBaseRepository<Product> productRepository)
    {
        _branchRepository = branchRepository;
        _warehouseRepository = warehouseRepository;
        _productRepository = productRepository;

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

        RuleFor(x => x.ProductId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(async (productId, _) =>
            {
                if (string.IsNullOrEmpty(productId))
                    return true;
                return await _productRepository.ExistAsync(x => x.Id == productId);
            })
            .WithMessage("Invalid product id provided, please select a valid one.");

        RuleFor(x => x.FromDate)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .WithMessage("From Date is required");

        RuleFor(x => x.ToDate)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .WithMessage("To Date is required");

        RuleFor(x => x)
            .Must(x => x.FromDate <= x.ToDate)
            .WithMessage("From Date must be less than or equal to To Date");
    }
}
