using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Users;

public class UpdateUserStatusCommandValidator : AbstractValidator<UpdateUserStatusCommand>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserStatusCommandValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;

        RuleFor(x => x.Id).NotNull().NotEmpty();

        RuleFor(x => x.Id)
            .MustAsync(BeAnExistingUser)
            .WithMessage("User doesn't exist.")
            .When(x => !string.IsNullOrEmpty(x.Id));

        RuleFor(x => x)
            .MustAsync(NotBeInGivenStatus)
            .WithMessage("User is already in given status.")
            .When(x => !string.IsNullOrEmpty(x.Id));
    }

    private async Task<bool> BeAnExistingUser(string userId, CancellationToken arg2)
    {
        return await _userRepository.ExistAsync(userId);
    }

    private async Task<bool> NotBeInGivenStatus(
        UpdateUserStatusCommand command,
        CancellationToken arg2
    )
    {
        var isActive = command.Status == Base.Domain.Enums.ActiveStatus.Active;

        return !await _userRepository.ExistAsync(x => x.Id == command.Id && x.IsActive == isActive);
    }
}
