using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using FluentValidation;

namespace Identity.Application.Commands.Bases;

public class SubscriberBaseCommandValidator : AbstractValidator<SubscriberBaseCommand>
{
    private readonly IGenericRepository _repository;

    public SubscriberBaseCommandValidator(
        IAuthenticationContextProvider securityContextProvider,
        IGenericRepository repository
    )
    {
        _repository = repository;

        var securityContext = securityContextProvider.GetAuthenticationContext();

        RuleFor(x => x.SubscriberType)
            .Cascade(CascadeMode.Stop)
            .IsInEnum()
            .WithMessage($"{nameof(SubscriberBaseCommand.SubscriberType)} invalid.")
            .Must(x => securityContext.IsSuperAdminUser())
            .WithMessage(x =>
                $"You don't have permission to change subscription for {nameof(Organization)}."
            )
            .When(x => x.SubscriberType == SubscriberType.USER);

        RuleFor(x => x.SubscriberId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .WithMessage($"{nameof(SubscriberBaseCommand.SubscriberId)} must not be empty.")
            .MustAsync(BeAnExistingOrganization)
            .WithMessage(
                $"{nameof(Organization)} {nameof(SubscriberBaseCommand.SubscriberId)} doesn't exist."
            )
            .When(x => x.SubscriberType == SubscriberType.USER);
        //.MustAsync(BeAnExistingRole)
        //.WithMessage(
        //    $"{nameof(Role)} {nameof(SubscriberBaseCommand.SubscriberId)} doesn't exist."
        //)
        //.When(x => x.SubscriberType == SubscriberType.ROLE);
    }

    private async Task<bool> BeAnExistingOrganization(string id, CancellationToken token)
    {
        return await _repository.ExistAsync<Organization>(id: id);
    }

    //private async Task<bool> BeAnExistingRole(string id, CancellationToken token)
    //{
    //    return await _repository.Exists(
    //        dataFilters: [DataFilter<Role>.Build(where: x => x.ItemId == id)]
    //    );
    //}
}
