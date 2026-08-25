using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Company;
using Base.Domain.Entities.CRM;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Reporting.Application.Queries.SalesQueries;

public class GetCustomerDateWiseProductSalesReportValidator : AbstractValidator<GetCustomerDateWiseProductSalesReportQuery>
{
    private readonly IBaseRepository<SalesOrder> _salesOrderRepository;
    private readonly IBaseRepository<Branch> _branchRepository;
    private readonly IBaseRepository<Customer> _customerRepository;

    public GetCustomerDateWiseProductSalesReportValidator(
        IBaseRepository<SalesOrder> salesOrderRepository,
        IBaseRepository<Branch> branchRepository,
        IBaseRepository<Customer> customerRepository)
    {
        _salesOrderRepository = salesOrderRepository;
        _branchRepository = branchRepository;
        _customerRepository = customerRepository;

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

        RuleFor(x => x.CustomerId)
            .Cascade(CascadeMode.Stop)
            .MustAsync(
                async (customerId, _) =>
                {
                    if (string.IsNullOrEmpty(customerId))
                        return true;
                    return await _customerRepository.ExistAsync(x => x.Id == customerId);
                }
            )
            .WithMessage("Invalid Customer id provided, please select valid one.");

        RuleFor(x => x)
            .MustAsync(ValidateDataExists)
            .WithMessage("No Sales orders found for the selected criteria");

    }

    private bool ValidDateRange(GetCustomerDateWiseProductSalesReportQuery query)
    {
        return query.FromDate <= query.ToDate;
    }

    private async Task<bool> ValidateDataExists(GetCustomerDateWiseProductSalesReportQuery query, CancellationToken cancellationToken)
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

        // Apply Customer filter
        if (!string.IsNullOrEmpty(query.CustomerId))
        {
            salesOrdersQuery = salesOrdersQuery.Where(po => po.CustomerId == query.CustomerId);
        }

        return await salesOrdersQuery.AnyAsync(cancellationToken);
    }
}