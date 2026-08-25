using Base.Application.Providers.Interfaces;
using Base.Application.Utilities;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;
using Identity.Application.Utilities;

namespace Identity.Application.Commands.Users;

public class UpdateUserPasswordCommandValidator : AbstractValidator<UpdateUserPasswordCommand>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserPasswordCommandValidator(
        IAuthenticationContextProvider authenticationContextProvider,
        IUserRepository userRepository
    )
    {
        _userRepository = userRepository;

        RuleFor(x => x.UserId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .WithMessage("UserId not valid.")
            .MustAsync(BeAnExistingUser)
            .WithMessage("User doesn't exist.");

        RuleFor(x => x.OldPassword)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeValidUserPassword)
            .WithMessage("Old password doesn't exist.");

        RuleFor(x => x.NewPassword)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must((cmd, x) => x != cmd.OldPassword)
            .WithMessage("New password can not be the same as the old password.")
            .When(x => !string.IsNullOrEmpty(x.UserId))
            .Must(PasswordUtility.BeStrongPassword)
            .WithMessage("New password not strong enough.");

        RuleFor(x => x)
            .Must(x => MustBeSuperAdminUser(authenticationContextProvider))
            .WithMessage("You are not authorized to change password.");
    }

    private static bool MustBeSuperAdminUser(
        IAuthenticationContextProvider authenticationContextProvider
    )
    {
        var authenticationContext = authenticationContextProvider.GetAuthenticationContext();
        return authenticationContext.IsSuperAdminUser();
    }

    private async Task<bool> BeAnExistingUser(string userId, CancellationToken arg2)
    {
        return await _userRepository.ExistAsync(userId);
    }

    private async Task<bool> BeValidUserPassword(
        UpdateUserPasswordCommand command,
        string oldPassword,
        CancellationToken arg2
    )
    {
        return await _userRepository.BeValidUserPassword(
            userId: command.UserId,
            password: oldPassword
        );
    }
}
