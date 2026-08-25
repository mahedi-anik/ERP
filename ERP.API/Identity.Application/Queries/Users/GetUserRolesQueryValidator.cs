using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Queries.Users;

public class GetUserRolesQueryValidator : AbstractValidator<GetUserRolesQuery>
{
    private readonly IUserRepository _userRepository;

    public GetUserRolesQueryValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;

        RuleFor(x => x.UserId).NotNull().NotEmpty().WithMessage("UserId not valid.");
        RuleFor(x => x.UserId)
            .MustAsync(BeAnExistingUser)
            .WithMessage("User doesn't exist.")
            .When(x => !string.IsNullOrEmpty(x.UserId));
    }

    private async Task<bool> BeAnExistingUser(string userId, CancellationToken arg2)
    {
        return await _userRepository.ExistAsync(userId);
    }
}
