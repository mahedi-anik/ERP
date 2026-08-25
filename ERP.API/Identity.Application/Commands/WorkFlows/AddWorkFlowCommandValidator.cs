using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Workflows;
using FluentValidation;

namespace Identity.Application.Commands.WorkFlows;

public class AddWorkFlowCommandValidator : AbstractValidator<AddWorkFlowCommand>
{
    private readonly IGenericRepository _genericRepository;

    public AddWorkFlowCommandValidator(IGenericRepository genericRepository)
    {
        _genericRepository = genericRepository;

        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(NotBeAnExistingWorkFlowName)
            .WithMessage("WorkFlow with this name already exists.");
    }

    private async Task<bool> NotBeAnExistingWorkFlowName(string name, CancellationToken arg2)
    {
        return !await _genericRepository.ExistAsync<WorkFlow>(x => x.Name == name);
    }
}
