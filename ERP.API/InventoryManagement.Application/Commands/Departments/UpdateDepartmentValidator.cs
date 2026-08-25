using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Departments;

public class UpdateDepartmentValidator : AbstractValidator<UpdateDepartmentCommand>
{
    private readonly IDepartmentRepository _repository;

    public UpdateDepartmentValidator(IDepartmentRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.DepartmentName).NotNull().NotEmpty();

    }

}
