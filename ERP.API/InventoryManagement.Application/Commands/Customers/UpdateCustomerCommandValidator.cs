using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Customers;

public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _repository;

    public UpdateCustomerCommandValidator(ICustomerRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id).NotNull().NotEmpty().WithMessage("ID is not valid.");
        RuleFor(x => x.CustomerName).NotNull().NotEmpty();
        RuleFor(x => x.Mobile).NotNull().NotEmpty();

    }
}
