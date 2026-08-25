using FluentValidation;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingsQueryValidator : AbstractValidator<GetOrganizationSettingsQuery>
{
    public GetOrganizationSettingsQueryValidator()
    {

    }
}