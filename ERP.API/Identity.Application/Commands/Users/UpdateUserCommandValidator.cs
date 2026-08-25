using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Validators;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using FluentValidation;
using Identity.Application.Commands.Users.Bases;

namespace Identity.Application.Commands.Users;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    private readonly IGenericRepository _genericRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider;

    public UpdateUserCommandValidator(
        IValidator<UserBaseCommand> userBaseCommandValidator,
        HasValidOrganizationContextValidator hasValidOrganizationContextValidator,
        IAuthenticationContextProvider authenticationContextProvider,
        IGenericRepository genericRepository
    )
    {
        _authenticationContextProvider = authenticationContextProvider;
        _genericRepository = genericRepository;

        var authContext = _authenticationContextProvider.GetAuthenticationContext();

        Include(userBaseCommandValidator);
        Include(hasValidOrganizationContextValidator);

        RuleFor(x => x.Id)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(
                async (userId, cancellation) =>
                {
                    return await _genericRepository.ExistAsync<AppUser>(userId);
                }
            )
            .WithMessage("User doesn't exist.");

        RuleFor(x => x.UserName)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(
                async (command, userName, cancellation) =>
                {
                    return !await genericRepository.ExistAsync<AppUser>(x =>
                        x.UserName.ToLower() == userName.ToLower() && x.Id != command.Id
                    );
                }
            )
            .WithMessage("Username already exists.")
            .When(x => !x.UserName.IsNullOrBlank());

        RuleFor(x => x.UserType)
            .Cascade(CascadeMode.Stop)
            .Must(x => authContext.User.UserType == Base.Domain.Enums.UserTypeEnum.SuperAdmin)
            .When(x => x.UserType == Base.Domain.Enums.UserTypeEnum.SuperAdmin)
            .WithMessage("Only Super Admin can create Super Admin users.")
            .Must(x =>
                authContext.User.UserType == Base.Domain.Enums.UserTypeEnum.SuperAdmin
                || authContext.User.UserType == Base.Domain.Enums.UserTypeEnum.Admin
            )
            .When(x => x.UserType == Base.Domain.Enums.UserTypeEnum.Admin)
            .WithMessage("Only Admin can create Admin users.");

        //RuleFor(x => x.Email)
        //    .MustAsync(NotBeAnExistingUserEmail)
        //    .WithMessage("Email already exists.")
        //    .When(x => !x.Email.IsNullOrBlank());

        //RuleFor(x => x.PhoneNumber)
        //    .MustAsync(NotBeAnExistingPhoneNumber)
        //    .WithMessage("Phone number is already in use.")
        //    .When(x => !x.PhoneNumber.IsNullOrBlank());

        RuleFor(x => x.Roles)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(x => x.Length > 0 && !x.Contains(BuiltInRoles.SuperAdmin))
            .MustAsync(BeAnExistingOrganizationRole)
            .WithMessage("Role doesn't exist.");
    }

    private async Task<bool> BeAnExistingUser(string userId, CancellationToken arg2)
    {
        return await _genericRepository.ExistAsync<AppUser>(userId);
    }

    //private async Task<bool> NotBeAnExistingUserEmail(
    //    UpdateUserCommand updateUserCommand,
    //    string email,
    //    CancellationToken token
    //)
    //{
    //    return !await _genericRepository.ExistAsync<User>(x =>
    //        x.Email == email && x.Id != updateUserCommand.Id
    //    );
    //}

    private async Task<bool> BeAnExistingOrganizationRole(
        UpdateUserCommand command,
        string[] roles,
        CancellationToken token
    )
    {
        var authContext = _authenticationContextProvider.GetAuthenticationContext();

        var userOrganizationId = command.OrganizationId.IsNullOrBlank()
            ? authContext.User.OrganizationId
            : command.OrganizationId;

        var availableRoles = await _genericRepository.FindAllAsync<AppRole>(x =>
            x.OrganizationId == userOrganizationId && roles.Contains(x.Name)
        );

        return availableRoles.Count == roles.Distinct().Count();
    }
}
