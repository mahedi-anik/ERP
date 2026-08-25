using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Employees;

public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    private readonly IEmployeeRepository _repository;

    public CreateEmployeeCommandValidator(IEmployeeRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.BranchId)
            .NotEmpty();

        RuleFor(x => x.PhoneNumber)
            .NotEmpty();

        RuleFor(x => x.PresentAddress)
            .NotEmpty();

        RuleFor(x => x.DepartmentId)
            .NotEmpty();

        RuleFor(x => x.DesignationId)
            .NotEmpty();

        RuleFor(x => x.EmployeeName)
            .NotEmpty()
            .MustAsync(NotBeAnExistingEmployee)
            .WithMessage("Employee already in use");
    }

    private async Task<bool> NotBeAnExistingEmployee(
        CreateEmployeeCommand command,
        string employeeName,
        CancellationToken cancellationToken)
    {
        return !await _repository.BeAnExistingEmployee(command.BranchId, command.EmployeeName);
    }
}