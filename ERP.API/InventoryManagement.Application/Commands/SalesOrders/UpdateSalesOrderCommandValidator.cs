using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.SalesOrders;

public class UpdateSalesOrderCommandValidator : AbstractValidator<UpdateSalesOrderCommand>
{
    private readonly ISalesOrderRepository _repository;

    public UpdateSalesOrderCommandValidator(ISalesOrderRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id).NotNull().NotEmpty().WithMessage("ID is not valid.");

        RuleFor(x => x.BranchId).NotNull().NotEmpty();
        RuleFor(x => x.CustomerId).NotNull().NotEmpty();
        RuleFor(x => x.EmployeeId).NotNull().NotEmpty();
        RuleFor(x => x.SalesOrderDetails).NotNull().NotEmpty();
    }
}
