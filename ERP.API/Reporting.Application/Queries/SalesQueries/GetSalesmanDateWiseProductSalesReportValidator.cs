using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.HRM;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Application.Queries.SalesQueries;

public class GetSalesmanDateWiseProductSalesReportValidator : AbstractValidator<GetSalesmanDateWiseProductSalesReportQuery>
{
    private readonly IBaseRepository<SalesOrder> _salesOrderRepository;
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<Employee> _employeeRepository;

    public GetSalesmanDateWiseProductSalesReportValidator(
        IBaseRepository<SalesOrder> salesOrderRepository,
        IBaseRepository<Branch> branchRepository,
        IBaseRepository<Employee> employeeRepository)
    {
        _salesOrderRepository = salesOrderRepository;
        _branchRepository = branchRepository;
        _employeeRepository = employeeRepository;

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
            .MustAsync(
                async (branchId, _) =>
                {
                    if (string.IsNullOrEmpty(branchId))
                        return true;
                    return await _branchRepository.ExistAsync(x => x.Id == branchId);
                }
            )
            .WithMessage("Invalid branch id provided, please select valid one.");

        RuleFor(x => x.SalesmanId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(
                async (salesmanId, _) =>
                {
                    if (string.IsNullOrEmpty(salesmanId))
                        return true;
                    return await _employeeRepository.ExistAsync(x => x.Id == salesmanId);
                }
            )
            .WithMessage("Invalid Salesman id provided, please select valid one.");

        RuleFor(x => x)
            .MustAsync(ValidateDataExists)
            .WithMessage("No Sales orders found for the selected criteria");

    }

    private bool ValidDateRange(GetSalesmanDateWiseProductSalesReportQuery query)
    {
        return query.FromDate <= query.ToDate;
    }

    private async Task<bool> ValidateDataExists(GetSalesmanDateWiseProductSalesReportQuery query, CancellationToken cancellationToken)
    {
        var fromDateTime = query.FromDate.ToDateTime(TimeOnly.MinValue);
        var toDateTime = query.ToDate.ToDateTime(TimeOnly.MaxValue);

        // Use GetAsQueryable with filter
        var salesOrdersQuery = _salesOrderRepository.GetAsQueryable(
            filter: po => po.OrderDate >= fromDateTime && po.OrderDate <= toDateTime
        );

        // Apply branch filter
        if (!string.IsNullOrEmpty(query.BranchId))
        {
            salesOrdersQuery = salesOrdersQuery.Where(po => po.BranchId == query.BranchId);
        }

        // Apply supplier filter
        if (!string.IsNullOrEmpty(query.SalesmanId))
        {
            salesOrdersQuery = salesOrdersQuery.Where(po => po.EmployeeId == query.SalesmanId);
        }

        return await salesOrdersQuery.AnyAsync(cancellationToken);
    }
}