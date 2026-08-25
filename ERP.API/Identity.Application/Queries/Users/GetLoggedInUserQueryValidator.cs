using FluentValidation;

namespace Identity.Application.Queries.Users;

public class GetLoggedInUserQueryValidator : AbstractValidator<GetLoggedInUserQuery>
{
    public GetLoggedInUserQueryValidator()
    {
    }
}
