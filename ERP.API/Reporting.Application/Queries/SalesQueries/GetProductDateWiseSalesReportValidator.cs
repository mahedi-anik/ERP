using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Application.Queries.SalesQueries;

public class GetProductDateWiseSalesReportValidator : AbstractValidator<GetProductDateWiseSalesReportQuery>
{
    private readonly IBaseRepository<SalesOrder> _salesOrderRepository;
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<Product> _productRepository;

    public GetProductDateWiseSalesReportValidator(
        IBaseRepository<SalesOrder> salesOrderRepository,
        IBaseRepository<Branch> branchRepository,
        IBaseRepository<Product> productRepository)
    {
        _salesOrderRepository = salesOrderRepository;
        _branchRepository = branchRepository;
        _productRepository = productRepository;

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
            .Must(ValidDateRange)
            .WithMessage("From Date must be less than or equal to To Date");

        RuleFor(x => x.BranchId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(async (branchId, _) =>
            {
                if (string.IsNullOrEmpty(branchId))
                    return true;
                return await _branchRepository.ExistAsync(x => x.Id == branchId);
            })
            .WithMessage("Invalid branch id provided, please select a valid one.");

        RuleFor(x => x.ProductId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(async (productId, _) =>
            {
                if (string.IsNullOrEmpty(productId))
                    return true;
                return await _productRepository.ExistAsync(x => x.Id == productId);
            })
            .WithMessage("Invalid product id provided, please select a valid one.");

        // Final check: Ensure data exists for the given criteria
        RuleFor(x => x)
            .MustAsync(ValidateDataExists)
            .WithMessage("No Sales orders found for the selected criteria");
    }

    private bool ValidDateRange(GetProductDateWiseSalesReportQuery query)
    {
        return query.FromDate <= query.ToDate;
    }

    private async Task<bool> ValidateDataExists(
        GetProductDateWiseSalesReportQuery query,
        CancellationToken cancellationToken)
    {
        var fromDateTime = query.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = query.ToDate.ToDateTime(TimeOnly.MaxValue);

        var salesOrdersQuery = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime
        );

        // Apply branch filter
        if (!string.IsNullOrEmpty(query.BranchId))
        {
            salesOrdersQuery = salesOrdersQuery.Where(po => po.BranchId == query.BranchId);
        }

        // Apply product filter
        if (!string.IsNullOrEmpty(query.ProductId))
        {
            salesOrdersQuery = salesOrdersQuery.Where(po =>
                po.SalesOrderDetails != null &&
                po.SalesOrderDetails.Any(detail => detail.ProductId == query.ProductId)
            );
        }

        return await salesOrdersQuery.AnyAsync(cancellationToken);
    }
}