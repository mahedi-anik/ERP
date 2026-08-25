using Creolytix.Base.Application.Extensions;
using Creolytix.Base.Domain.Enums;
using FluentValidation;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class CheckActiveFeatureSubscriptionQueryValidator
    : AbstractValidator<CheckActiveFeatureSubscriptionQuery>
{
    public CheckActiveFeatureSubscriptionQueryValidator()
    {
        RuleFor(x => x.FeatureTypes).NotNull().NotEmpty();
        RuleFor(x => x.FeatureTypes)
            .Must(x => x is not null && x.Length != 0)
            .WithMessage(
                $"{nameof(CheckActiveFeatureSubscriptionQuery.FeatureTypes).CamelToName()} can not be empty."
            )
            .When(x => x.FeatureTypes is not null && x.FeatureTypes.Length != 0);

        RuleForEach(x => x.FeatureTypes)
            .Must(BeAValidFeatureType)
            .WithMessage(
                $"{nameof(CheckActiveFeatureSubscriptionQuery.FeatureTypes).CamelToName()} invalid."
            )
            .When(x => x.FeatureTypes is not null && x.FeatureTypes.Length != 0);
    }

    private static bool BeAValidFeatureType(FeatureType type)
    {
        return Enum.IsDefined(enumType: typeof(FeatureType), value: type);
    }
}
