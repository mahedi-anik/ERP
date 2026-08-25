using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Customers;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    private readonly ICustomerRepository _repository;

    public CreateCustomerCommandValidator(ICustomerRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.BranchId)
            .NotEmpty();

        RuleFor(x => x.Mobile)
            .NotEmpty();

        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .MustAsync(NotBeAnExistingCustomer)
            .WithMessage("Customer Name already in use");
    }

    private async Task<bool> NotBeAnExistingCustomer(
        CreateCustomerCommand command,
        string customerName,
        CancellationToken cancellationToken)
    {
        return !await _repository.BeAnExistingCustomer(command.BranchId, command.CustomerName);
    }
}