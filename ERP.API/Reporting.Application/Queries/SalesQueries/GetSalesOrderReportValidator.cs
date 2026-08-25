using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.InventoryManagement;
using FluentValidation;

namespace Reporting.Application.Queries.SalesQueries;

public class GetSalesOrderReportValidator : AbstractValidator<GetSalesOrderReportQuery>
{
    private readonly IBaseRepository<SalesOrder> _salesOrderRepository;

    public GetSalesOrderReportValidator(IBaseRepository<SalesOrder> salesOrderRepository)
    {
        _salesOrderRepository = salesOrderRepository;

        RuleFor(x => x.SalesOrderId)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Sales Order ID is required");

        RuleFor(x => x)
            .MustAsync(ValidateSalesOrderExists)
            .WithMessage("Sales Order not found with the provided ID");
    }

    private async Task<bool> ValidateSalesOrderExists(
        GetSalesOrderReportQuery query,
        CancellationToken cancellationToken)
    {
        return await _salesOrderRepository.ExistAsync(
            po => po.Id == query.SalesOrderId);
    }
}