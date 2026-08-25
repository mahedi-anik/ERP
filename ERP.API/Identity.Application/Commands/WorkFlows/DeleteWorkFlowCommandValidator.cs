using Base.Application.Repositories.Interfaces;
using FluentValidation;

namespace Identity.Application.Commands.WorkFlows;

public class DeleteWorkFlowCommandValidator : AbstractValidator<DeleteWorkFlowCommand>
{
    private readonly IWorkFlowRepository _workFlowRepository;

    public DeleteWorkFlowCommandValidator(IWorkFlowRepository workFlowRepository)
    {
        _workFlowRepository = workFlowRepository;

        RuleFor(x => x.Id).NotNull().NotEmpty();

        RuleFor(x => x.Id)
            .MustAsync(BeAnExistingWorkFlow)
            .WithMessage("WorkFlow doesn't exists.")
            .When(x => !string.IsNullOrEmpty(x.Id));
    }

    private async Task<bool> BeAnExistingWorkFlow(string workFlowId, CancellationToken arg2)
    {
        return await _workFlowRepository.ExistAsync(workFlowId);
    }
}
