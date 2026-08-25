using System.Data;
using System.Linq.Expressions;
using Application.DataModel.Context;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.System;
using Base.Shared.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Base.Application.Services;

public class UserService(
    IUserStore<AppUser> store,
    IOptions<IdentityOptions> optionsAccessor,
    IPasswordHasher<AppUser> passwordHasher,
    IEnumerable<IUserValidator<AppUser>> userValidators,
    IEnumerable<IPasswordValidator<AppUser>> passwordValidators,
    ILookupNormalizer keyNormalizer,
    IdentityErrorDescriber errors,
    IServiceProvider services,
    ILogger<UserManager<AppUser>> logger,
    ApplicationDbContext context,
    IMapper mapper,
    //IDataRepository<UserTaggingRequest> userTaggingRequestRepository,
    //IBasicService generalDataService,
    //IUserRepository userRepository,
    IGenericRepository genericRepository,
    IOptions<AppSettings> appSettings,
    IEmailService emailService
//IOptions<SecurityConfig> securityConfig
)
    : UserManager<AppUser>(
        store,
        optionsAccessor,
        passwordHasher,
        userValidators,
        passwordValidators,
        keyNormalizer,
        errors,
        services,
        logger
    )
{
    private readonly AppSettings _appSettings = appSettings.Value;
    private const string resetPasswordPrefix = "BT_";
    private readonly string[] prohibitedPasswordKeywords = { " " };
    private const string weakPasswordErrorMessage = "Password is not complex enough";
    private const string minimumPasswordAgeErrorMessage =
        "Password cannot be changed within {0} day(s)";
    private const string alreadyPasswordResetErrorMessage =
        "This user's password is already resetted";
    private const string oldPasswordReuseErrorMessage = "Last 5 passwords cannot be re-used";

    public async Task<UserResponse> GetUserById(string userId)
    {
        UserResponse userModel = null;
        var userEntity = await context
            .Users.Include(i => i.UserRoles)
            .ThenInclude(i => i.Role)
            //.Include(i => i.Brands)
            .FirstOrDefaultAsync(x => x.Id == userId);
        if (userEntity != null)
            userModel = mapper.Map<UserResponse>(userEntity);
        return userModel;
    }

    public record UserQuery(string SearchText, string UserName, int PageNumber, int PageSize);

    public async Task<QueryRecordsResponse<UserResponse>> GetUserList(UserQuery userQuery)
    {
        var dbset = genericRepository
            .GetAsQueryable<AppUser>()
            .Include(i => i.UserRoles)
            .Where(x => x.UserRoles.All(ur => ur.RoleId != BuiltInRoles.SuperAdmin));
        //Users.Include(i => i.Department).AsQueryable();

        Expression<Func<AppUser, bool>> dataFilters = null;

        if (!string.IsNullOrEmpty(userQuery.SearchText))
        {
            dataFilters = dataFilters.And(x =>
                x.UserName.Contains(userQuery.SearchText) || x.Email.Contains(userQuery.SearchText)
            );
        }
        if (!string.IsNullOrEmpty(userQuery.UserName))
        {
            dataFilters = dataFilters.And(x => x.UserName.Contains(userQuery.UserName));
        }

        var response = await genericRepository.FindManyAsync(
            dataFilters: dataFilters,
            pageIndex: userQuery.PageNumber,
            pageSize: userQuery.PageSize,
            dbset: dbset
        );

        return new QueryRecordsResponse<UserResponse>
        {
            Count = response.Count,
            Records = mapper.Map<UserResponse[]>(response.Records),
        };
    }

    public async Task<List<UserResponse>> GetUsersByNamesAsync(string userNames)
    {
        var userNameList = userNames.Split(',');

        var result = await context
            .Users.Where(x =>
                userNameList.Contains(x.UserName)
                && x.IsActive
                && x.UserRoles.All(ur => ur.RoleId != BuiltInRoles.SuperAdmin)
            )
            .Select(user => new UserResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
            })
            .ToListAsync();
        return result;
    }

    public async Task<UserMinimalResponse> GetUser(string userId)
    {
        var result = await context
            .Users.Where(x =>
                x.Id == userId
                && x.IsActive
                && x.UserRoles.All(ur => ur.RoleId != BuiltInRoles.SuperAdmin)
            )
            .Select(user => new UserMinimalResponse
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
            })
            .FirstOrDefaultAsync();

        return result;
    }

    public async Task<List<UserMinimalResponse>> GetUsersByRoleNamesAsync(string roleNames)
    {
        var roleNameList = roleNames.Split(',');
        var result = await (
            from role in context.Roles
            join userRole in context.UserRoles on role.Id equals userRole.RoleId
            join user in context.Users on userRole.UserId equals user.Id
            where
                roleNameList.Contains(role.Name)
                && user.IsActive
                && user.UserRoles.All(ur => ur.RoleId != BuiltInRoles.SuperAdmin)
            select new UserMinimalResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
            }
        ).Distinct().ToListAsync();
        return result;
    }

    public async Task<AppUser> GetUserByPhoneNumberAsync(string phoneNumber)
    {
        if (phoneNumber.Length < 11)
        {
            throw new DataException("Provided Phone number is not valid");
        }
        var user = await context
            .Users.Where(w => w.PhoneNumber.EndsWith(phoneNumber))
            .FirstOrDefaultAsync();
        if (user == null)
            throw new DataException("No user has been found with provided Phone number");
        return user;
    }

    public async Task<AppUser> UpdateUserPassword(string userId, string password)
    {
        var user = await FindByIdAsync(userId) ?? throw new DataException("User not found.");

        var token = await GeneratePasswordResetTokenAsync(user: user);
        var result = await ResetPasswordAsync(user: user, token: token, newPassword: password);

        if (result.Succeeded == false)
        {
            throw new DataException(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        //userEntity.PasswordHash = PasswordHasher.HashPassword(userEntity, password); // password.Encrypt();

        //await UpdateAsync(userEntity);

        return user;
    }

    //public async Task SaveUser(UserModel model)
    //{
    //    var isNewUser = false;
    //    if (model == null)
    //    {
    //        throw new CustomException(Constants.NoDataErrorMessage);
    //    }
    //    if (string.IsNullOrEmpty(model.FirstName))
    //    {
    //        throw new CustomException(
    //            string.Format(Constants.RequiredErrorMessage, nameof(model.FirstName))
    //        );
    //    }
    //    if (string.IsNullOrEmpty(model.LastName))
    //    {
    //        throw new CustomException(
    //            string.Format(Constants.RequiredErrorMessage, nameof(model.LastName))
    //        );
    //    }
    //    //if (string.IsNullOrEmpty(model.PasswordHash))
    //    //{
    //    //    throw new CustomException(string.Format(Constants.RequiredErrorMessage, nameof(model.PasswordHash)));
    //    //}
    //    if (string.IsNullOrEmpty(model.PhoneNumber))
    //    {
    //        throw new CustomException(
    //            string.Format(Constants.RequiredErrorMessage, nameof(model.PhoneNumber))
    //        );
    //    }
    //    if (string.IsNullOrEmpty(model.Email))
    //    {
    //        throw new CustomException(
    //            string.Format(Constants.RequiredErrorMessage, nameof(model.Email))
    //        );
    //    }

    //    var user = await FindByEmailAsync(model.Email);
    //    //var user = await FindByNameAsync(model.Email);
    //    if (user != null && user.Id != model.Id)
    //    {
    //        throw new CustomException(Constants.EmailExistsErrorMessage);
    //    }
    //    if (
    //        user != null
    //        && user.Id != model.Id
    //        && (user.EmailConfirmed || user.EmailVerificationTimeLimit < DateTime.Now)
    //    )
    //    {
    //        throw new CustomException(Constants.EmailExistsErrorMessage);
    //    }
    //    var newuser = await Users
    //        .Where(w => w.PhoneNumber == model.PhoneNumber)
    //        .FirstOrDefaultAsync();
    //    if (
    //        newuser != null
    //        && newuser.Id != model.Id
    //        && (
    //            newuser.PhoneNumberConfirmed
    //            || newuser.PhoneNumberVerificationTimeLimit < DateTime.Now
    //        )
    //    )
    //    {
    //        throw new CustomException(Constants.ContactNoExistsErrorMessage);
    //    }

    //    if (user == null)
    //    {
    //        isNewUser = true;
    //        user = new User();
    //    }
    //    mapper.Map(model, user);

    //    //user.EmailVerificationCode = new Random().Next(100000, 999999).ToString();
    //    //user.PhoneNumberVerificationCode = new Random().Next(100000, 999999).ToString();
    //    //user = await SendVerificationCodes(user);

    //    user.UserName = model.Email;

    //    bool? isCompanyUser;
    //    var role = GetDefaultRole(
    //        user.Email,
    //        out isCompanyUser,
    //        _appSettings.IsCompanyProfileSegregationEnabled
    //    );
    //    user.IsCompanyUser = isCompanyUser;

    //    if (isNewUser)
    //    {
    //        await CreateAsync(user, user.PasswordHash);
    //    }
    //    else
    //    {
    //        await UpdateSecurityStampAsync(user);
    //        await UpdateAsync(user);
    //    }
    //    var roleList = await GetRolesAsync(user); // = model.Roles.Split(',').ToList();
    //    await RemoveFromRolesAsync(user, roleList);
    //    await AddToRolesAsync(user, model.Roles);

    //    //result = new AuthenticationResponse()
    //    //{
    //    //    User = await GetAuthenticatedUser(user),
    //    //    AccessToken = SetAuthenticationToken(user)
    //    //};
    //}

    //public async Task<AuthenticationResponse> GetAuthenicatedUser(User user)
    //{
    //    var authenticatedUser = new AuthenticationResponse();
    //    authenticatedUser.User = await GetAuthenticatedUser(user);
    //    authenticatedUser.AccessToken = SetAuthenticationToken(user);
    //    authenticatedUser.Roles = (await GetRolesAsync(user)).ToList();
    //    authenticatedUser.Permissions = await GetUserPermissionsAsync(user.Id);
    //    authenticatedUser.DistributionPoint = await GetUserDistributionPoint(user.Id);
    //    authenticatedUser.Brands = await GetUserBrandsAsync(user.Id);
    //    return authenticatedUser;
    //}

    //public async Task<AuthenticatedUser> GetAuthenticatedUser(User user)
    //{
    //    var verificationType = await GetUserAccountVerificationPolicy();
    //    return new AuthenticatedUser()
    //    {
    //        Id = user.Id,
    //        FirstName = user.FirstName,
    //        LastName = user.LastName,
    //        EmailConfirmed = user.EmailConfirmed,
    //        PhoneNumberConfirmed = user.PhoneNumberConfirmed,
    //        VerificationType = verificationType,
    //        Status = user.Status,
    //        IsPasswordResetRequired = user.IsTemporaryPassword,
    //    };
    //}

    //public string SetAuthenticationToken(User user)
    //{
    //    var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_appSettings.Secret));
    //    double tokenExpiryTime = _appSettings.ExpiryTimeout;
    //    var tokenHandler = new JwtSecurityTokenHandler();

    //    var options = new IdentityOptions();

    //    var tokenDescriptor = new SecurityTokenDescriptor
    //    {
    //        Subject = new ClaimsIdentity(
    //            new Claim[]
    //            {
    //                new Claim(options.ClaimsIdentity.UserIdClaimType, user.Id),
    //                new Claim("LoggedOn", DateTime.Now.ToString()),
    //            }
    //        ),
    //        SigningCredentials = new SigningCredentials(
    //            key,
    //            SecurityAlgorithms.HmacSha256Signature
    //        ),
    //        Issuer = _appSettings.Site,
    //        Audience = _appSettings.Audience,
    //        Expires = DateTime.Now.AddMinutes(tokenExpiryTime),
    //    };
    //    var token = tokenHandler.CreateToken(tokenDescriptor);
    //    var userToken = tokenHandler.WriteToken(token);
    //    return userToken;
    //}

    //public async Task<User> VerifyOTPAsync(
    //    VerificationRequest request,
    //    User user,
    //    bool forPasswordReset = false
    //)
    //{
    //    if (user == null)
    //    {
    //        throw new Exception(Constants.UserNotFoundErrorMessage);
    //    }
    //    VerificationType verificationType;
    //    if (forPasswordReset)
    //        verificationType = VerificationType.SMS;
    //    else
    //        verificationType = await GetUserAccountVerificationPolicy();

    //    if (
    //        (
    //            (
    //                verificationType == VerificationType.Both
    //                || verificationType == VerificationType.SMS
    //            )
    //                && user.PhoneNumberVerificationTimeLimit >= DateTime.Now
    //            || verificationType == VerificationType.Email
    //        )
    //        && (
    //            (
    //                verificationType == VerificationType.Both
    //                || verificationType == VerificationType.Email
    //            )
    //                && user.EmailVerificationTimeLimit >= DateTime.Now
    //            || verificationType == VerificationType.SMS
    //        )
    //    )
    //    {
    //        if (
    //            !(
    //                (
    //                    (
    //                        verificationType == VerificationType.Both
    //                        || verificationType == VerificationType.SMS
    //                    )
    //                        && user.PhoneNumberVerificationCode
    //                            == EncryptionProvider.TDESEncrypt(request.OTP)
    //                    || verificationType == VerificationType.Email
    //                )
    //                && (
    //                    (
    //                        verificationType == VerificationType.Both
    //                        || verificationType == VerificationType.Email
    //                    )
    //                        && user.EmailVerificationCode
    //                            == EncryptionProvider.TDESEncrypt(request.EmailVerificationCode)
    //                    || verificationType == VerificationType.SMS
    //                )
    //            )
    //        )
    //        {
    //            throw new CustomException(Constants.CodeVerificationFailedErrorMessage);
    //        }
    //        if (forPasswordReset)
    //        {
    //            user.PreviousStatus = user.Status;
    //            user.Status = UserStatus.PasswordResetted;
    //        }
    //        else
    //        {
    //            user.Status =
    //                user.PreviousStatus == UserStatus.UnRegistered
    //                || user.PreviousStatus == UserStatus.VerificationPending
    //                    ? UserStatus.Registered
    //                    : user.PreviousStatus;
    //            user.PreviousStatus = UserStatus.VerificationPending;
    //        }
    //        user = VerifyUser(user);
    //        user.ModifiedBy = user.Id;
    //        user.ModifiedDate = DateTime.Now;
    //        await UpdateAsync(user);
    //        return user;
    //    }
    //    throw new CustomException(Constants.VerificationCodeExpiredErrorMessage);
    //}

    //public User VerifyUser(User user)
    //{
    //    user.PhoneNumberConfirmed = user.EmailConfirmed = true;
    //    user.PhoneNumberVerificationCode = user.EmailVerificationCode = null;
    //    user.PhoneNumberVerificationTimeLimit = user.EmailVerificationTimeLimit = null;
    //    return user;
    //}

    //public async Task<VerificationType> GetUserAccountVerificationPolicy()
    //{
    //    var config = await _generalDataService.GetCompanyConfigurationByKeyAsync(
    //        Constants.VerificationTypeKey
    //    );
    //    return (VerificationType)Convert.ToInt16(config.Value);
    //}

    //public async Task<bool> SendOTPAsync(User user, bool forPasswordReset = false)
    //{
    //    short timeout;
    //    if (user == null)
    //    {
    //        throw new Exception(Constants.UserNotFoundErrorMessage);
    //    }
    //    VerificationType verificationType;
    //    if (forPasswordReset)
    //        verificationType = VerificationType.SMS;
    //    else
    //        verificationType = await GetUserAccountVerificationPolicy();

    //    if (
    //        (
    //            (
    //                verificationType == VerificationType.Both
    //                || verificationType == VerificationType.SMS
    //            )
    //                && (
    //                    user.PhoneNumberVerificationCode == null
    //                    || DateTime.Now > user.PhoneNumberVerificationTimeLimit
    //                )
    //            || verificationType == VerificationType.Email
    //        )
    //        && (
    //            (
    //                verificationType == VerificationType.Both
    //                || verificationType == VerificationType.Email
    //            )
    //                && (
    //                    user.EmailVerificationCode == null
    //                    || DateTime.Now > user.EmailVerificationTimeLimit
    //                )
    //            || verificationType == VerificationType.SMS
    //        )
    //    )
    //    {
    //        user.EmailVerificationCode = new Random().Next(100000, 999999).ToString();
    //        user.PhoneNumberVerificationCode = new Random().Next(100000, 999999).ToString();
    //        user = await SendVerificationCodes(user, forPasswordReset);
    //        await UpdateAsync(user);
    //        return true;
    //    }
    //    var limit =
    //        user.PhoneNumberVerificationTimeLimit == null
    //            ? user.EmailVerificationTimeLimit
    //            : user.PhoneNumberVerificationTimeLimit;
    //    timeout = (short)(((DateTime)limit - DateTime.Now).TotalMinutes + 1);
    //    throw new CustomException(
    //        string.Format(Constants.VerificationCodeResendErrorMessage, timeout)
    //    );
    //}

    //public async Task<User> SendVerificationCodes(User user, bool forPasswordReset = false)
    //{
    //    var verificationType = await GetUserAccountVerificationPolicy();

    //    try
    //    {
    //        if (
    //            !forPasswordReset && verificationType == VerificationType.Both
    //            || verificationType == VerificationType.Email
    //        )
    //        {
    //            var configs = await _generalDataService.GetCompanyConfigurationsAsync();
    //            var subjectConfig = configs
    //                .Where(w => w.Key == Constants.VerificationEmailSubjectKey)
    //                .FirstOrDefault();
    //            var bodyConfig = configs
    //                .Where(w => w.Key == Constants.VerificationEmailFormatKey)
    //                .FirstOrDefault();
    //            var body = string.Format(
    //                bodyConfig?.Value ?? Constants.OnboardingVerificationEmailFormat,
    //                user.EmailVerificationCode
    //            );
    //            await emailService.SendMail(
    //                new List<string> { user.Email },
    //                subjectConfig?.Value ?? Constants.OnboardingVerificationEmailSubject,
    //                body,
    //                true
    //            );
    //        }
    //        if (
    //            verificationType == VerificationType.Both
    //            || verificationType == VerificationType.SMS
    //        )
    //        {
    //            var config = await _generalDataService.GetCompanyConfigurationByKeyAsync(
    //                Constants.SMSOTPFormatKey
    //            );
    //            var sms = string.Format(
    //                config?.Value ?? Constants.OnboardingVerificationSMSFormat,
    //                user.PhoneNumberVerificationCode
    //            );
    //            await SMSService.SendSMS(user.PhoneNumber, sms);
    //        }
    //    }
    //    catch (Exception)
    //    {
    //        throw;
    //    }

    //    user.PhoneNumberConfirmed = user.EmailConfirmed = true;
    //    user.EmailVerificationCode = EncryptionProvider.TDESEncrypt(user.EmailVerificationCode);
    //    user.PhoneNumberVerificationCode = EncryptionProvider.TDESEncrypt(
    //        user.PhoneNumberVerificationCode
    //    );

    //    if (
    //        !forPasswordReset && verificationType == VerificationType.Both
    //        || verificationType == VerificationType.Email
    //    )
    //    {
    //        user.EmailVerificationTimeLimit = DateTime.Now.AddMinutes(
    //            _appSettings.VerificationCodeTimeout
    //        );
    //        user.EmailConfirmed = false;
    //    }
    //    if (verificationType == VerificationType.Both || verificationType == VerificationType.SMS)
    //    {
    //        user.PhoneNumberVerificationTimeLimit = DateTime.Now.AddMinutes(
    //            _appSettings.VerificationCodeTimeout
    //        );
    //        user.PhoneNumberConfirmed = false;
    //    }
    //    user.ModifiedBy = user.Id;
    //    user.ModifiedDate = DateTime.Now;
    //    user.PreviousStatus = user.Status;
    //    user.Status = UserStatus.VerificationPending;
    //    return user;
    //}

    //public async Task<string> ChangePassword(ChangePasswordRequest entity)
    //{
    //    var password = string.Empty;

    //    if (entity != null)
    //    {
    //        var isChangingOwnPassword = string.IsNullOrEmpty(entity.UserId);
    //        var userId = isChangingOwnPassword ? entity.CurrentUserId : entity.UserId;
    //        var user = await FindByIdAsync(userId);

    //        if (user != null)
    //        {
    //            var transaction = await context.Database.BeginTransactionAsync();
    //            try
    //            {
    //                if (isChangingOwnPassword)
    //                {
    //                    if (
    //                        !user.IsTemporaryPassword
    //                        && (DateTime.Now - user.PasswordChangeDate.Value).TotalHours
    //                            < _securityConfig.MinimumPasswordAge * 24
    //                    )
    //                    {
    //                        throw new CustomException(
    //                            string.Format(
    //                                minimumPasswordAgeErrorMessage,
    //                                _securityConfig.MinimumPasswordAge
    //                            )
    //                        );
    //                    }

    //                    //var oldPasswords = await _context.UserPassswords.Where(w => w.UserId == userId).OrderBy(o => o.PasswordChangeDate).ToListAsync();
    //                    user.PasswordHash = PasswordHasher.HashPassword(user, entity.Password);
    //                    await ValidatePassword(entity.Password, user, new List<string>()); // oldPasswords.Select(s => s.PasswordHash).ToList());

    //                    //if (oldPasswords.Count >= passwordStorageCapacity)
    //                    //    _context.UserPassswords.Remove(oldPasswords[0]);
    //                    //var userPass = new UserPasssword() { UserId = currentUserId, PasswordHash = user.PasswordHash, PasswordChangeDate = DateTime.Now };
    //                    //await _context.UserPassswords.AddAsync(userPass);

    //                    //user.SecurityStamp = string.Empty;
    //                    await UpdateSecurityStampAsync(user);
    //                }
    //                else
    //                {
    //                    if (user.IsTemporaryPassword)
    //                    {
    //                        throw new CustomException(alreadyPasswordResetErrorMessage);
    //                    }
    //                    password = GetIntitialPassword();
    //                    user.PasswordHash = PasswordHasher.HashPassword(user, password);
    //                    user.SecurityStamp = EncryptionProvider.Encrypt(
    //                        password.Replace(resetPasswordPrefix, ""),
    //                        _securityConfig.EncryptionKey
    //                    );
    //                }
    //                user.ModifiedDate = user.PasswordChangeDate = DateTime.Now;
    //                user.ModifiedBy = entity.CurrentUserId;
    //                user.IsTemporaryPassword = !isChangingOwnPassword;
    //                user.AccessFailedCount = 0;
    //                user.LockoutEnd = null;
    //                await UpdateAsync(user);
    //                await context.SaveChangesAsync();
    //                await transaction.CommitAsync();
    //            }
    //            catch (CustomException)
    //            {
    //                if (transaction != null)
    //                    await transaction.RollbackAsync();
    //                throw;
    //            }
    //            catch (Exception)
    //            {
    //                if (transaction != null)
    //                    await transaction.RollbackAsync();
    //                throw;
    //            }
    //            return password;
    //        }
    //    }

    //    throw new CustomException("Invalid request");
    //}

    //private string GetIntitialPassword()
    //{
    //    return string.Concat(resetPasswordPrefix, new Random().Next(100000, 999999));
    //}

    //private async Task ValidatePassword(
    //    string password,
    //    User user,
    //    List<string> oldPasswords,
    //    int passwordStorageCapacity = 5
    //)
    //{
    //    if (string.IsNullOrEmpty(password))
    //        throw new CustomException("Password cannot be empty");
    //    if (password.Length < _securityConfig.MinimumPasswordLength)
    //        throw new CustomException(
    //            string.Format(
    //                "Minimum password length is {0}",
    //                _securityConfig.MinimumPasswordLength
    //            )
    //        );
    //    if (prohibitedPasswordKeywords.Any(x => password.ToLower().Contains(x)))
    //        throw new CustomException("Password contains prohibited keywords");
    //    //if (password.ToLower().Contains(user.UserName.ToLower()))
    //    //    throw new CustomException("Password must not contain login id or username");

    //    var passwordStrength = 0;
    //    if (password.Any(c => !char.IsWhiteSpace(c)))
    //        passwordStrength++;
    //    if (password.Any(c => char.IsUpper(c)))
    //        passwordStrength++;
    //    if (password.Any(c => char.IsLower(c)))
    //        passwordStrength++;
    //    if (password.Any(c => char.IsDigit(c)))
    //        passwordStrength++;
    //    if (password.Any(c => !char.IsLetterOrDigit(c)))
    //        passwordStrength++;
    //    if (passwordStrength < _securityConfig.PasswordStrength)
    //        throw new CustomException(weakPasswordErrorMessage);

    //    foreach (var oldPassword in oldPasswords.Take(passwordStorageCapacity))
    //    {
    //        var oldUser = new User() { PasswordHash = oldPassword };
    //        if (await CheckPasswordAsync(oldUser, password))
    //            throw new CustomException(
    //                string.Format(oldPasswordReuseErrorMessage, passwordStorageCapacity)
    //            );
    //    }
    //}

    //public async Task<List<UserResponse>> GetUnverifiedUserListAsync()
    //{
    //    var data = await Users
    //        .Where(w => w.IsActive && (!w.EmailConfirmed || !w.PhoneNumberConfirmed))
    //        .Include(i => i.Department)
    //        .ToListAsync();
    //    return mapper.Map<List<UserResponse>>(data);
    //}

    //public async Task<List<UserResponse>> GetCompanyUserListAsync(string userId)
    //{
    //    var data = await (
    //        from user in Users
    //            .Include(i => i.Department)
    //            .Include(i => i.Brands)
    //            .ThenInclude(i => i.Brand)
    //        where
    //            user.Id != userId
    //            && user.IsActive
    //            && user.IsCompanyUser.Value
    //            && user.EmailConfirmed
    //            && user.PhoneNumberConfirmed
    //        select new UserResponse
    //        {
    //            Id = user.Id,
    //            UserName = user.UserName,
    //            FullName = string.Format("{0} {1}", user.FirstName, user.LastName),
    //            DepartmentName = user.Department.Name,
    //            Email = user.Email,
    //            OrganizationName = user.OrganizationName,
    //            PhoneNumber = user.PhoneNumber,
    //            Designation = user.Designation,
    //            IsTemporaryPassword = user.IsTemporaryPassword,
    //            ERPCode = user.ERPCode,
    //            Brands = user.Brands.Select(s => s.Brand.Name).ToList(),
    //            Roles = (
    //                from userRole in context.UserRoles
    //                join role in context.Roles on userRole.RoleId equals role.Id
    //                where userRole.UserId == user.Id
    //                select role.Name
    //            ).ToList(),
    //        }
    //    ).ToListAsync();
    //    return data;
    //}

    //public async Task<string> GetOnboardedUserDefaultRole()
    //{
    //    return (
    //        await context
    //            .CompanyConfigurations.Where(w => w.Key == Constants.OnboardedUserDefaultRoleKey)
    //            .FirstOrDefaultAsync()
    //    ).Value;
    //}

    //private bool IsCompanyUser(string emailAddress, string emailDomain)
    //{
    //    return !string.IsNullOrEmpty(emailAddress)
    //        && emailAddress.EndsWith(string.Format("@{0}", emailDomain));
    //}

    //public async Task<UserModel> GetUserModelAsync(string userId)
    //{
    //    UserModel model = null;

    //    var user = await FindByIdAsync(userId);
    //    if (user != null && user.IsActive)
    //    {
    //        model = mapper.Map<UserModel>(user);
    //        model.UserRoles = await GetUserRolesModelAsync(userId);
    //        model.Roles = model.UserRoles.Select(x => x.RoleName).ToList();

    //        Expression<Func<RoleModule, bool>> moduleFilter = f =>
    //            model.UserRoles.Select(s => s.RoleId).Contains(f.RoleId);

    //        var roleModules = await context
    //            .RoleModules.Where(moduleFilter)
    //            .Include(i => i.SecurityModule)
    //            .Include(i => i.AccessLevels)
    //            .Where(w => !string.IsNullOrEmpty(w.SecurityModule.URL))
    //            .ToListAsync();
    //        model.RoleModules = mapper.Map<List<RoleModuleModel>>(roleModules);

    //        var roleAccesses = await (
    //            from securityAccess in context.AppResources
    //            join moduleAccess in context.ModuleResources
    //                on securityAccess.Id equals moduleAccess.ResourceId
    //            join accessLevel in context.ResourceAccessLevels
    //                on moduleAccess.ResourceId equals accessLevel.ResourceId
    //            join roleModuleAccessLevel in context.RoleModuleAccessLevels on 0 equals 0
    //            join roleModule in context.RoleModules
    //                on roleModuleAccessLevel.RoleModuleId equals roleModule.Id
    //            where
    //                (
    //                    accessLevel.AccessLevelId == roleModuleAccessLevel.AccessLevelId
    //                    || accessLevel.AccessLevelId == 99
    //                )
    //                && model.RoleModules.Select(s => s.Id).Contains(roleModule.Id)
    //                && moduleAccess.ModuleId == roleModule.ModuleId
    //            select securityAccess
    //        )
    //            .Distinct()
    //            .ToListAsync();
    //        model.RoleAccesses = mapper.Map<List<AppResourceModel>>(roleAccesses);
    //    }

    //    return model;
    //}

    public async Task<List<UserMinimalResponse>> GetUsersByRoleIdsAsync(string[] roleIds)
    {
        List<UserMinimalResponse> model = await context
            .UserRoles.Where(x => roleIds.Contains(x.RoleId))
            .Join(context.Users, ur => ur.UserId, u => u.Id, (ur, u) => u)
            .Select(x => new UserMinimalResponse
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                PhoneNumber = x.PhoneNumber,
            })
            .ToListAsync();
        return model;
    }

    public async Task<List<UserMinimalResponse>> GetUsersByActionGroupFilterAsync(
        string roleIds,
        ActionGroupFilterModel filter
    )
    {
        var roleIdList = roleIds.Split(',').ToList();

        var models = new List<UserMinimalResponse>();
        //if (filter != null)
        //{
        //    var accountManagerIndex = roleIdList.IndexOf(
        //        Constants.Btrac_PartnerManagementAccountManager_RoleId
        //    );
        //    if (accountManagerIndex >= 0)
        //    {
        //        roleIdList.RemoveAt(accountManagerIndex);

        //        models.InsertRange(0, await (
        //                from user in context.Users
        //                join manager in context.DistributionPointManagers on 0 equals 0
        //                where
        //                    manager.DistributionPointId == filter.DistributorId
        //                    && manager.ManagerId == user.Id
        //                select new UserMinimalResponse()
        //                {
        //                    Id = user.Id,
        //                    Name = user.FullName,
        //                    Email = user.Email,
        //                    PhoneNumber = user.PhoneNumber,
        //                }
        //            ).Distinct().ToListAsync());
        //    }

        //    var productManagerIndex = roleIdList.IndexOf(Constants.Btrac_ProductManagement_RoleId);
        //    if (productManagerIndex >= 0)
        //    {
        //        roleIdList.RemoveAt(productManagerIndex);
        //        models.InsertRange(0, await (
        //                from user in context.Users.Include(i => i.Brands)
        //                join userRole in context.UserRoles on user.Id equals userRole.UserId
        //                where
        //                    userRole.RoleId == Constants.Btrac_ProductManagement_RoleId
        //                        && user.Brands.Count == 0
        //                    || user.Brands.Any(x => x.BrandId == filter.BrandId)
        //                select new UserMinimalResponse()
        //                {
        //                    Id = user.Id,
        //                    Name = user.FullName,
        //                    Email = user.Email,
        //                    PhoneNumber = user.PhoneNumber,
        //                }
        //            ).Distinct().ToListAsync());
        //    }

        //    if (roleIdList.Any(x => Constants.PartnerRoleIds.Contains(x)))
        //    {
        //        var partnerRoleIdList = roleIdList
        //            .Where(w => Constants.PartnerRoleIds.Contains(w))
        //            .ToList();
        //        roleIdList = roleIdList.Where(w => !partnerRoleIdList.Any(x => x == w)).ToList();

        //        models.InsertRange(0, await (
        //                from user in context.Users
        //                join userRole in context.UserRoles on user.Id equals userRole.UserId
        //                join distUser in context.DistributionPointUsers on 0 equals 0
        //                where partnerRoleIdList.Contains(userRole.RoleId)
        //                where
        //                    distUser.DistributionPointId == filter.DistributorId
        //                    && distUser.UserId == user.Id
        //                select new UserMinimalResponse()
        //                {
        //                    Id = user.Id,
        //                    Name = user.FullName,
        //                    Email = user.Email,
        //                    PhoneNumber = user.PhoneNumber,
        //                }
        //            ).Distinct().ToListAsync());
        //    }
        //}

        if (roleIdList.Count > 0)
        {
            models.InsertRange(
                0,
                await context
                    .UserRoles.Where(x => roleIdList.Contains(x.RoleId))
                    .Join(context.Users, ur => ur.UserId, u => u.Id, (ur, u) => u)
                    .Select(x => new UserMinimalResponse
                    {
                        Id = x.Id,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        Email = x.Email,
                        PhoneNumber = x.PhoneNumber,
                    })
                    .Distinct()
                    .ToListAsync()
            );
        }

        return [.. models.Where(w => w.Id != SeedDataConstants.UserId_SuperAdmin)];
    }

    //public async Task<List<UserMinimalResponse>> GetUsersByIdsAsync(string userIds)
    //{
    //    var userIdList = userIds.Split(',');
    //    List<UserMinimalResponse> model = await context
    //        .Users.Where(w => userIdList.Contains(w.Id))
    //        .Select(x => new UserMinimalResponse
    //        {
    //            Id = x.Id,
    //            Name = x.FullName,
    //            Email = x.Email,
    //            PhoneNumber = x.PhoneNumber,
    //        })
    //        .Distinct()
    //        .ToListAsync();
    //    return model;
    //}

    //public async Task<DistributionPointModel> GetUserDistributionPoint(string userId)
    //{
    //    var distributionPoint = (
    //        await context
    //            .DistributionPointUsers.Where(w => w.UserId == userId)
    //            .Include(i => i.DistributionPoint)
    //            .FirstOrDefaultAsync()
    //    )?.DistributionPoint;
    //    if (distributionPoint != null)
    //        return mapper.Map<DistributionPointModel>(distributionPoint);
    //    return null;
    //}

    //public async Task<List<BrandModel>> GetUserBrandsAsync(string userId)
    //{
    //    var brands = await context
    //        .UserBrands.Where(w => w.UserId == userId)
    //        .Include(i => i.Brand)
    //        .Select(s => s.Brand)
    //        .ToListAsync();
    //    if (brands != null && brands.Count > 0)
    //        return mapper.Map<List<BrandModel>>(brands);
    //    return null;
    //}

    //public async Task<List<UserRoleModel>> GetUserRolesModelAsync(string userId)
    //{
    //    var result = await context
    //        .UserRoles.Include(i => i.Role)
    //        .Where(x => x.UserId == userId)
    //        .ToListAsync();
    //    return mapper.Map<List<UserRoleModel>>(result);
    //}

    //public async Task<List<UserRole>> GetUserRolesAsync(string userId)
    //{
    //    Expression<Func<UserRole, bool>> filter = f => f.UserId == userId;
    //    return await context.UserRoles.Where(filter).ToListAsync();
    //}

    ////public async Task<List<Permission>> GetFlattenUserPermissionsAsync(string userId)
    ////{
    ////    var roles = await GetUserRolesAsync(userId);
    ////    Expression<Func<RoleModule, bool>> filter = f => roles.Select(s => s.RoleId).Contains(f.RoleId);
    ////    return await _context.RoleModules
    ////                         .Where(filter)
    ////                         .Include(i => i.AccessLevels)
    ////                         .Include(i => i.SecurityModule)
    ////                         .Select(s => new Permission() { SecurityModule = s.SecurityModule, AccessLevels = s.AccessLevels })
    ////                         .Where(w => !string.IsNullOrEmpty(w.SecurityModule.URL)).ToListAsync();
    ////}

    //public async Task<List<SecurityModuleModel>> GetSecurityModulesAsync()
    //{
    //    var modules = await context.SecurityModules.Include(i => i.ModuleResources).ToListAsync();
    //    var moduleModel = mapper.Map<List<SecurityModuleModel>>(modules);
    //    return moduleModel;
    //}

    //public async Task<List<MenuPermission>> GetUserPermissionsAsync(string userId)
    //{
    //    var roles = await GetUserRolesAsync(userId);
    //    Expression<Func<RoleModule, bool>> filter = f =>
    //        roles.Select(s => s.RoleId).Contains(f.RoleId);
    //    var permissions = await context
    //        .RoleModules.Include(i => i.SecurityModule)
    //        .Include(i => i.AccessLevels)
    //        .ThenInclude(x => x.AccessLevel)
    //        .Join(
    //            context.UserRoles.Where(x => x.UserId == userId),
    //            rm => rm.RoleId,
    //            ur => ur.RoleId,
    //            (rm, ur) => rm
    //        )
    //        //.Where(filter)
    //        .Select(s => new Permission()
    //        {
    //            SecurityModule = s.SecurityModule,
    //            AccessLevels = s.AccessLevels,
    //            StatusKeys = s.StatusKeys,
    //        })
    //        .ToListAsync();

    //    var result = new List<MenuPermission>();
    //    foreach (
    //        var permission in permissions
    //            .Where(w => w.SecurityModule.ParentModuleId == null)
    //            .DistinctBy(d => d.SecurityModule)
    //            .OrderBy(o => o.SecurityModule.Order)
    //    )
    //    {
    //        result.Add(await AddMenu(permission, permissions));
    //    }
    //    return result;
    //}

    //private async Task<MenuPermission> AddMenu(Permission permission, List<Permission> permissions)
    //{
    //    var menuPermission = new MenuPermission
    //    {
    //        Id = permission.SecurityModule.Id,
    //        ModuleCode = permission.SecurityModule.ModuleCode,
    //        LinkText = permission.SecurityModule.LinkText,
    //        URL = permission.SecurityModule.URL,
    //        HasQueryParam = permission.SecurityModule.HasQueryParam,
    //        IsMenuItem = permission.SecurityModule.IsMenuItem,
    //        //menuPermission.IsVisible = permission.SecurityModule.IsVisible;
    //        Icon = permission.SecurityModule.Icon,
    //        ModuleType = permission.SecurityModule.ModuleType,
    //        StatusKeys = permission.StatusKeys,
    //    };

    //    if (permission.AccessLevels?.Count > 0)
    //        menuPermission.PermissionLevelNames = permission
    //            .AccessLevels.Select(s => s.AccessLevel.AccessLevelName)
    //            .ToList();

    //    var childPermissions = permissions
    //        .Where(w => w.SecurityModule.ParentModuleId == permission.SecurityModule.Id)
    //        .OrderBy(o => o.SecurityModule.Order)
    //        .ToList();

    //    if (childPermissions.Count() > 0)
    //    {
    //        menuPermission.ChildMenuPermissions = new List<MenuPermission>();
    //        foreach (var childPermission in childPermissions.DistinctBy(d => d.SecurityModule))
    //        {
    //            menuPermission.ChildMenuPermissions.Add(
    //                await AddMenu(childPermission, permissions)
    //            );
    //        }
    //    }
    //    return menuPermission;
    //}

    //public async Task<DataTable> GetUserReportAsync(UserReportFilter filter)
    //{
    //    return await userRepository.GetUserReportAsync(filter);
    //}

    //public async Task<DashboardData> GetDashboardDataAsync(string userId)
    //{
    //    var parameters = new[]
    //    {
    //        new SqlParameter()
    //        {
    //            ParameterName = "@UserId",
    //            Direction = ParameterDirection.Input,
    //            SqlDbType = SqlDbType.VarChar,
    //            Value = userId,
    //        },
    //    };
    //    var data = await context
    //        .DashboardData.FromSqlRaw("SP_GetBtracDashboardData @UserId", parameters)
    //        .ToListAsync();
    //    return data.FirstOrDefault();
    //}
}
