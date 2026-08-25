using Base.Domain.Enums;
using FluentValidation;
using Identity.Application.Commands.Bases;
using Identity.Application.Validators.Interfaces;

namespace Identity.Application.Commands.EntitySubscriptionSettings;

public class AddEntitySubscriptionSettingsCommandValidator
    : AbstractValidator<AddEntitySubscriptionSettingsCommand>
{
    public AddEntitySubscriptionSettingsCommandValidator(
        SubscriberBaseCommandValidator commandBaseValidator,
        IValidator<IHasEntitySubscriptionSegments> hasEntitySubscriptionSegmentsValidator
    )
    {
        RuleFor(x => x).SetValidator(validator: commandBaseValidator);

        Include(hasEntitySubscriptionSegmentsValidator);

        // entity subscription is only enabled for roles
        RuleFor(x => x.SubscriberType)
            .IsInEnum()
            .Must(x => x == SubscriberType.USER)
            .WithMessage($"{nameof(AddEntitySubscriptionSettingsCommand.SubscriberType)} invalid.");
    }
}
