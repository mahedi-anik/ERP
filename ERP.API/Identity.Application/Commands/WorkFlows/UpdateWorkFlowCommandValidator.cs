using Base.Application.Repositories.Interfaces;
using Base.Application.Validators;
using FluentValidation;

namespace Identity.Application.Commands.WorkFlows;

public class UpdateWorkFlowCommandValidator : AbstractValidator<UpdateWorkFlowCommand>
{
    private readonly IWorkFlowRepository _workFlowRepository;

    public UpdateWorkFlowCommandValidator(
        IWorkFlowRepository workFlowRepository,
        HasValidOrganizationContextValidator hasValidOrganizationalContext
    )
    {
        _workFlowRepository = workFlowRepository;

        Include(hasValidOrganizationalContext);

        RuleFor(x => x.Id).NotNull().NotEmpty();

        RuleFor(x => x)
            .MustAsync(BeAnExistingWorkFlow)
            .WithMessage("WorkFlow doesn't exists.")
            .When(x => !string.IsNullOrEmpty(x.Id));

        RuleFor(x => x.Features).NotNull().NotEmpty();
    }

    private async Task<bool> BeAnExistingWorkFlow(
        UpdateWorkFlowCommand command,
        CancellationToken arg2
    )
    {
        return await _workFlowRepository.ExistAsync(command.Id);
    }
}
