using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

public class DeleteOrganizationScheduleGenerationRuleCommandValidator
    : AbstractValidator<DeleteOrganizationScheduleGenerationRuleCommand>
{
    private readonly IGenericRepository _repository;

    public DeleteOrganizationScheduleGenerationRuleCommandValidator(IGenericRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingOrganizationPaymentRule)
            .WithMessage($"{nameof(OrganizationScheduleGenerationRule)} doesn't exists.");
    }

    private async Task<bool> BeExistingOrganizationPaymentRule(string id, CancellationToken token)
    {
        var exist = await _repository.ExistAsync<OrganizationScheduleGenerationRule>(id);

        return exist;
    }
}
