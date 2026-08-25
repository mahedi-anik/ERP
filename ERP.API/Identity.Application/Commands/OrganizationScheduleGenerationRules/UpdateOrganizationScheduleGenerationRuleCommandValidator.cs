using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

public class UpdateOrganizationScheduleGenerationRuleCommandValidator
    : AbstractValidator<UpdateOrganizationScheduleGenerationRuleCommand>
{
    private readonly IGenericRepository _repository;

    public UpdateOrganizationScheduleGenerationRuleCommandValidator(
        IGenericRepository repository,
        IValidator<AddOrganizationScheduleGenerationRuleCommand> addOrganizationPaymentRuleValidator
    )
    {
        _repository = repository;

        Include(addOrganizationPaymentRuleValidator);

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingOrganizationScheduleGenerationRule)
            .WithMessage($"{nameof(OrganizationScheduleGenerationRule)} doesn't exists.");
    }

    private async Task<bool> BeExistingOrganizationScheduleGenerationRule(
        string id,
        CancellationToken token
    )
    {
        var exist = await _repository.ExistAsync<OrganizationScheduleGenerationRule>(id);

        return exist;
    }
}
