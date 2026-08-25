using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Departments;

public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentCommand>
{
    private readonly IDepartmentRepository _repository;

    public CreateDepartmentValidator(IDepartmentRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.DepartmentName)
            .MustAsync(NotBeAnExistingDepartmentName)
            .WithMessage("Department Name already in use");
    }

    private async Task<bool> NotBeAnExistingDepartmentName(
        string departmentName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingDepartment(departmentName);
    }

}
