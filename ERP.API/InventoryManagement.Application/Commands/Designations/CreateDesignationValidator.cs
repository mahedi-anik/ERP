using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Designations;

public class CreateDesignationValidator : AbstractValidator<CreateDesignationCommand>
{
    private readonly IDesignationRepository _repository;

    public CreateDesignationValidator(IDesignationRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.DepartmentId).NotNull().NotEmpty();

        RuleFor(x => x.DesignationName)
            .MustAsync(NotBeAnExistingDesignationName)
            .WithMessage("Designation Name already in use");
    }

    private async Task<bool> NotBeAnExistingDesignationName(
        string designationName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingDesignation(designationName);
    }
}
