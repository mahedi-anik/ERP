using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Branches;

public class UpdateBranchValidator : AbstractValidator<UpdateBranchCommand>
{
    private readonly IBranchRepository _repository;

    public UpdateBranchValidator(IBranchRepository repository)
    {
        _repository = repository;
        RuleFor(x => x.Id).NotNull().NotEmpty();
        RuleFor(x => x.CompanyId).NotNull().NotEmpty();
        RuleFor(x => x.BranchName).NotNull().NotEmpty();

    }

}
