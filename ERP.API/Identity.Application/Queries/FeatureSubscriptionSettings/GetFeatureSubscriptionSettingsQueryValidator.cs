using Creolytix.Base.Application.Extensions;
using Creolytix.Base.Domain.Enums;
using FluentValidation;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class GetFeatureSubscriptionSettingsQueryValidator
    : AbstractValidator<GetFeatureSubscriptionSettingsQuery>
{
    public GetFeatureSubscriptionSettingsQueryValidator(
        SubscriberQueryBaseValidator queryBaseValidator
    )
    {
        RuleFor(x => x).SetValidator(validator: queryBaseValidator);

        RuleForEach(x => x.FeatureTypes)
            .Must(BeAValidFeatureType)
            .When(x => x.FeatureTypes != null)
            .WithMessage(
                $"{nameof(GetFeatureSubscriptionSettingsQuery.FeatureTypes).CamelToName()} invalid."
            );
    }

    private static bool BeAValidFeatureType(FeatureType type)
    {
        return Enum.IsDefined(enumType: typeof(FeatureType), value: type);
    }
}
