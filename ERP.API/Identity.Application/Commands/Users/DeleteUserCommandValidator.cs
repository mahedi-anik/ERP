using System.Linq.Expressions;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;

namespace Identity.Application.Commands.Users;

public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilterHelper;

    public DeleteUserCommandValidator(
        IUserRepository userRepository,
        IOrganizationalContextDataFilterService organizationalContextDataFilterHelper
    )
    {
        _userRepository = userRepository;
        _organizationalContextDataFilterHelper = organizationalContextDataFilterHelper;

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(BeAnExistingUser)
            .WithMessage("User doesn't exist.");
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
