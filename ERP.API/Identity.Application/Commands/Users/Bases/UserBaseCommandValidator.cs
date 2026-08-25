using Base.Application.Extensions;
using Base.Application.Repositories.Interfaces;
using FluentValidation;

namespace Identity.Application.Commands.Users.Bases;

public class UserBaseCommandValidator : AbstractValidator<UserBaseCommand>
{
    public UserBaseCommandValidator(IGenericRepository genericRepository)
    {
        RuleFor(x => x.FirstName).NotNull().NotEmpty();

        //RuleFor(x => x.LastName).NotNull().NotEmpty();

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(e => e.Contains('@'))
            .WithMessage("Invalid email.")
            .When(x => !x.Email.IsNullOrBlank());

        RuleFor(x => x.PhoneNumber).NotNull().NotEmpty();
    }
}
