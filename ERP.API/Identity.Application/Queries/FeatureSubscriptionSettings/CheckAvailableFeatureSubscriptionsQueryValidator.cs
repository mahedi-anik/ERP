using Creolytix.SubscriptionManagement.Application.Commands.Bases;
using FluentValidation;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class CheckAvailableFeatureSubscriptionsQueryValidator
    : AbstractValidator<CheckAvailableFeatureSubscriptionsQuery>
{
    public CheckAvailableFeatureSubscriptionsQueryValidator(
        SubscriberBaseCommandValidator commandBaseValidator
    )
    {
        RuleFor(x => x).SetValidator(validator: commandBaseValidator);
    }
}
