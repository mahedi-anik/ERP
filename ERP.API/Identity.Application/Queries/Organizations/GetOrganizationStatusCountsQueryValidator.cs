using FluentValidation;

namespace Identity.Application.Queries.Organizations;

public class GetOrganizationStatusCountsQueryValidator : AbstractValidator<GetOrganizationStatusCountsQuery>
{
    public GetOrganizationStatusCountsQueryValidator()
    {
    }
}