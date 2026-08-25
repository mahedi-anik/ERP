using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;
using Identity.Application.Utilities;

namespace Identity.Application.Commands.Users;

public class UpdateLoggedInUserPasswordCommandValidator
    : AbstractValidator<UpdateLoggedInUserPasswordCommand>
{
    private readonly IAuthenticationContextProvider _authenticationContextProvider;
    private readonly IUserRepository _userRepository;

    public UpdateLoggedInUserPasswordCommandValidator(
        IAuthenticationContextProvider authenticationContextProvider,
        IUserRepository userRepository
    )
    {
        _userRepository = userRepository;
        _authenticationContextProvider = authenticationContextProvider;

        RuleFor(x => x.OldPassword)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeValidUserPassword)
            .WithMessage("Old password invalid.");

        RuleFor(x => x.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(PasswordUtility.BeStrongPassword)
            .WithMessage("New password not strong enough.");

        RuleFor(x => x)
            .Must(x => x.NewPassword == x.ConfirmPassword)
            .WithMessage("New password must match with Confirm password.")
            .Must(x => x.NewPassword != x.OldPassword)
            .WithMessage("New password can not be the same as the old password.")
            .When(x => !x.NewPassword.IsNullOrBlank() && !x.OldPassword.IsNullOrBlank());
    }

    private async Task<bool> BeValidUserPassword(string oldPassword, CancellationToken arg2)
    {
        var authContext = _authenticationContextProvider.GetAuthenticationContext();
        var userId = authContext.User.Id;

        return await _userRepository.BeValidUserPassword(userId: userId, password: oldPassword);
    }
}
