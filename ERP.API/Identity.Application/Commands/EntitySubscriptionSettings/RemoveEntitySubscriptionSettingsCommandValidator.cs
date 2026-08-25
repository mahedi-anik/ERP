using FluentValidation;
using Identity.Application.Commands.Bases;
using Identity.Application.Validators.Interfaces;

namespace Identity.Application.Commands.EntitySubscriptionSettings;

public class RemoveEntitySubscriptionSettingsCommandValidator
    : AbstractValidator<RemoveEntitySubscriptionSettingsCommand>
{
    public RemoveEntitySubscriptionSettingsCommandValidator(
        SubscriberBaseCommandValidator commandBaseValidator,
        IValidator<IHasEntitySubscriptionSegments> hasEntitySubscriptionSegmentsValidator
    )
    {
        RuleFor(x => x).SetValidator(validator: commandBaseValidator);

        Include(hasEntitySubscriptionSegmentsValidator);
    }
}
