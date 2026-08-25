using FluentValidation;
using InventoryManagement.Application.Repositories.Interfaces;

namespace InventoryManagement.Application.Commands.Branches;

public class CreateBranchValidator : AbstractValidator<CreateBranchCommand>
{
    private readonly IBranchRepository _repository;

    public CreateBranchValidator(IBranchRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.CompanyId).NotNull().NotEmpty();

        RuleFor(x => x.BranchName)
            .MustAsync(NotBeAnExistingBranchName)
            .WithMessage("Branch Name already in use");

        RuleFor(x => x.SequenceId)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingSequenceId)
            .WithMessage("Id already exists");
    }

    private async Task<bool> NotBeAnExistingBranchName(
        string branchName,
        CancellationToken token
    )
    {
        return !await _repository.BeAnExistingBranch(branchName);
    }

    private async Task<bool> NotBeAnExistingSequenceId(
        int? sequenceId,
        CancellationToken cancellationToken
    )
    {
        return !await _repository.IsSequenceIdExisting(sequenceId);
    }
}
