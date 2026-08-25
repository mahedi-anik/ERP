using FluentValidation;

namespace Identity.Application.Queries.Organizations;

public class GetOrganizationsQueryValidator : AbstractValidator<GetOrganizationsQuery>
{
    public GetOrganizationsQueryValidator()
    {
        RuleFor(x => x.FromDate)
            .Must(x => x < DateTime.MaxValue && x > DateTime.MinValue)
            .When(x => x.FromDate != null);

        RuleFor(x => x.ToDate)
            .Must(x => x < DateTime.MaxValue && x > DateTime.MinValue)
            .When(x => x.ToDate != null);

        RuleFor(x => x)
            .Must(x => x.ToDate >= x.FromDate)
            .WithMessage($"{nameof(GetOrganizationsQuery.ToDate)} can not be less than {nameof(GetOrganizationsQuery.FromDate)}.")
            .When(x => x.FromDate != null && x.ToDate != null);

        RuleFor(x => x)
            .Must(x => x.FromDate <= x.ToDate)
            .WithMessage($"{nameof(GetOrganizationsQuery.FromDate)} can not be greater than {nameof(GetOrganizationsQuery.ToDate)}.")
            .When(x => x.FromDate != null && x.ToDate != null);
    }
}