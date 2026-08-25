using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.SalesOrders;

public class CreateSalesOrderCommandValidator : AbstractValidator<CreateSalesOrderCommand>
{
    private readonly ISalesOrderRepository _repository;

    public CreateSalesOrderCommandValidator(ISalesOrderRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.BranchId)
            .NotEmpty();

        RuleFor(x => x.CustomerId)
            .NotEmpty();

        RuleFor(x => x.EmployeeId)
            .NotEmpty();

        RuleFor(x => x.SalesOrderDetails)
            .NotEmpty();
    }

}