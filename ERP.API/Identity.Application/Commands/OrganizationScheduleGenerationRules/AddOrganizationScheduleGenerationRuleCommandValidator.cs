using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;

namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

public class AddOrganizationScheduleGenerationRuleCommandValidator
    : AbstractValidator<AddOrganizationScheduleGenerationRuleCommand>
{
    private readonly IGenericRepository _repository;

    public AddOrganizationScheduleGenerationRuleCommandValidator(IGenericRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.OrganizationId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeExistingOrganization)
            .WithMessage($"{nameof(Organization)} not exist.");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage(
                $"{nameof(AddOrganizationScheduleGenerationRuleCommand.Amount)} must be greater than 0."
            );

        RuleFor(x => x.NumberOfDaysToPay)
            .GreaterThan(0)
            .WithMessage(
                $"{nameof(AddOrganizationScheduleGenerationRuleCommand.NumberOfDaysToPay)} must be greater than 0."
            );
    }

    private async Task<bool> BeExistingOrganization(string organizationId, CancellationToken token)
    {
        var organizationExist = await _repository.ExistAsync<Organization>(organizationId);

        return organizationExist;
    }
}
