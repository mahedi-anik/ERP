using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Designations;

public class UpdateDesignationValidator : AbstractValidator<UpdateDesignationCommand>
{
    private readonly IDesignationRepository _repository;

    public UpdateDesignationValidator(IDesignationRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.DesignationName).NotNull().NotEmpty();

    }

}
