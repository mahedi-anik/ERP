using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Employees;

public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    private readonly IEmployeeRepository _repository;

    public UpdateEmployeeCommandValidator(IEmployeeRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id).NotNull().NotEmpty().WithMessage("ID is not valid.");

        RuleFor(x => x.BranchId).NotNull().NotEmpty();
        RuleFor(x => x.DepartmentId).NotNull().NotEmpty();
        RuleFor(x => x.DesignationId).NotNull().NotEmpty();
        RuleFor(x => x.EmployeeName).NotNull().NotEmpty();
        RuleFor(x => x.PhoneNumber).NotNull().NotEmpty();
    }
}
