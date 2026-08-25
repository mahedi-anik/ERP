using FluentValidation;
using Identity.Application.Commands.Users.Bases;

namespace Identity.Application.Commands.Users;

public class UpdateLoggedInUserCommandValidator : AbstractValidator<UpdateLoggedInUserCommand>
{
    public UpdateLoggedInUserCommandValidator(IValidator<UserBaseCommand> userBaseCommandValidator)
    {
        Include(userBaseCommandValidator);
    }
}
