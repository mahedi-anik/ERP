using Base.Application.Extensions;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Authentication;

public class AuthenticateCommandValidator : AbstractValidator<AuthenticateCommand>
{
    private readonly IUserRepository _userRepository;

    public AuthenticateCommandValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;

        RuleFor(x => x.UserName).NotNull().NotEmpty();

        RuleFor(x => x.Password).NotNull().NotEmpty();

        RuleFor(x => x)
            .Cascade(CascadeMode.Stop)
            .MustAsync(BeValidUserNamePassword)
            .WithMessage("Invalid user name or password.")
            .MustAsync(BeActiveUser)
            .WithMessage("User is Inactive.")
            .When(x => !x.UserName.IsNullOrBlank() && !x.Password.IsNullOrBlank());
    }

    private async Task<bool> BeValidUserNamePassword(
        AuthenticateCommand command,
        CancellationToken arg2
    )
    {
        return await _userRepository.BeValidUserNamePassword(
            userName: command.UserName,
            password: command.Password
        );
    }

    private async Task<bool> BeActiveUser(AuthenticateCommand command, CancellationToken arg2)
    {
        return await _userRepository.BeActiveUser(userName: command.UserName);
    }
}
