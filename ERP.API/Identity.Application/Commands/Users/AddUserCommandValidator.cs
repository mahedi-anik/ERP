using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Validators;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using FluentValidation;
using Identity.Application.Commands.Users.Bases;

namespace Identity.Application.Commands.Users;

public class AddUserCommandValidator : AbstractValidator<AddUserCommand>
{
    private readonly IGenericRepository _genericRepository;
    private readonly IAuthenticationContextProvider _authenticationContextProvider;
    private readonly IOrganizationalContextDataFilterService _organizationalContextDataFilterService;

    public AddUserCommandValidator(
        IValidator<UserBaseCommand> userBaseCommandValidator,
        IAuthenticationContextProvider authenticationContextProvider,
        IGenericRepository genericRepository,
        HasValidOrganizationContextValidator hasValidOrganizationalContext,
        IOrganizationalContextDataFilterService organizationalContextDataFilterService
    )
    {
        _authenticationContextProvider = authenticationContextProvider;
        _genericRepository = genericRepository;
        _organizationalContextDataFilterService = organizationalContextDataFilterService;

        var authContext = _authenticationContextProvider.GetAuthenticationContext();

        Include(userBaseCommandValidator);
        Include(hasValidOrganizationalContext);

        RuleFor(x => x.UserName)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .MustAsync(
                async (userName, cancellation) =>
                {
                    return !await genericRepository.ExistAsync<AppUser>(x =>
                        x.UserName.ToLower() == userName.ToLower()
                    );
                }
            )
            .WithMessage("User name already exists.")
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

        //RuleFor(x => x.Password)
        //    .NotNull().NotEmpty();

        //RuleFor(x => x.Password)
        //    .Must(BeStrongPassword)
        //    .WithMessage("Password not strong enough.")
        //    .When(x => !x.Password.IsNullOrBlank());

        //RuleFor(x => x.ConfirmPassword)
        //    .NotNull().NotEmpty();

        //RuleFor(x => x)
        //    .Must(x => x.Password == x.ConfirmPassword)
        //    .WithMessage("Confirm password must match with Password.")
        //    .When(x => !x.Password.IsNullOrBlank() && !x.ConfirmPassword.IsNullOrBlank());

        //RuleFor(x => x.ProfileImageUrl).NotNull().NotEmpty();

        //RuleFor(x => x.PhoneNumber)
        //    .Cascade(CascadeMode.Stop)
        //    .NotNull().NotEmpty()
        //    .MustAsync(NotBeAnExistingPhoneNumber)
        //    .WithMessage("Phone number is already in use.");

        RuleFor(x => x.Roles)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .Must(x => x.Length > 0 && !x.Contains(BuiltInRoles.SuperAdmin))
            .WithMessage("Invalid roles provided.")
            .MustAsync(BeAnExistingOrganizationRole)
            .WithMessage("Role doesn't exist.");
    }

    //public static bool BeStrongPassword(string password)
    //{
    //    if (
    //        password.IsNullOrBlank()
    //        || password.Length < 8
    //        || password.Length > 14
    //        || !password.Any(char.IsUpper)
    //        || !password.Any(char.IsLower)
    //        || password.Contains(" ")
    //    )
    //        return false;

    //    string specialCh = @"%!@#$%^&*()?/>.<,:;'\|}]{[_~`+=-" + "\"";
    //    char[] specialChArray = specialCh.ToCharArray();
    //    char[] passArray = password.ToCharArray();

    //    if (!passArray.Any(x => specialChArray.Contains(x)))
    //        return false;

    //    return true;
    //}

    //private async Task<bool> NotBeAnExistingUserEmail(string email, CancellationToken token)
    //{
    //    return !await _genericRepository.ExistAsync<User>(x => x.Email == email);
    //}

    //private async Task<bool> NotBeAnExistingPhoneNumber(string phoneNumber, CancellationToken token)
    //{
    //    return !await genericRepository.ExistAsync<User>(x => x.phoneNumber==phoneNumber);
    //}

    private async Task<bool> BeAnExistingOrganizationRole(
        AddUserCommand command,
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

        return availableRoles.Count == roles.Length;
    }
}
