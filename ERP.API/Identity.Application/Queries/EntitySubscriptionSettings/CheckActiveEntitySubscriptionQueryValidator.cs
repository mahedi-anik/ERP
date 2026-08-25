using FluentValidation;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class CheckActiveEntitySubscriptionQueryValidator
    : AbstractValidator<CheckActiveEntitySubscriptionQuery>
{
    public CheckActiveEntitySubscriptionQueryValidator()
    {
        RuleFor(x => x.EntityIds).NotNull().NotEmpty();

        RuleFor(x => x.EntityType).IsInEnum();
    }
}
