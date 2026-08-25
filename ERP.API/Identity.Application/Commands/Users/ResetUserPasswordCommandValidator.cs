using System.Linq.Expressions;
using Base.Application.Extensions;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;
using Identity.Application.Utilities;

namespace Identity.Application.Commands.Users;

public class ResetUserPasswordCommandValidator : AbstractValidator<ResetUserPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilterHelper;

    public ResetUserPasswordCommandValidator(
        IUserRepository userRepository,
        IOrganizationalContextDataFilterService organizationalContextDataFilterHelper
    )
    {
        _userRepository = userRepository;
        _organizationalContextDataFilterHelper = organizationalContextDataFilterHelper;

        RuleFor(x => x.UserId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingUser)
            .WithMessage("User doesn't exist.");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(PasswordUtility.BeStrongPassword)
            .WithMessage("Password not strong enough.")
            .When(x => !x.Password.IsNullOrBlank());

        RuleFor(x => x.ConfirmPassword).NotNull().NotEmpty();

        RuleFor(x => x)
            .Must(x => x.Password == x.ConfirmPassword)
            .WithMessage("Password must match with Confirm password.")
            .When(x =>
                !string.IsNullOrEmpty(x.UserId)
                && !x.Password.IsNullOrBlank()
                && !x.ConfirmPassword.IsNullOrBlank()
            );
    }

    private async Task<bool> BeAnExistingUser(string userId, CancellationToken arg2)
    {
        Expression<Func<AppUser, bool>> dataFilters = x => x.Id == userId;

        dataFilters =
            await _organizationalContextDataFilterHelper.AddOrganizationalContextDataFilter(
                dataFilters
            );

        return await _userRepository.ExistAsync(dataFilters);
    }
}
