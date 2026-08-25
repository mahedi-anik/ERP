using System.Linq.Expressions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services;
using Base.Domain.Entities.Identity;
using Identity.Application.Repositories.Interfaces;
using Identity.Domain.Entities;

namespace Identity.Infrastructure.Persistence;

public class AccountActivationRequestRepository(
    IBaseRepository<AccountActivationRequest> repository,
    IAuthenticationContextProvider authenticationContext,
    IUserRepository userRepository,
    UserService userService
) : IAccountActivationRequestRepository
{
    #region Methods

    public async Task<AccountActivationRequest> CreateAccountActivationRequest(
        AccountActivationRequest accountActivationRequest
    )
    {
        var authCtx = authenticationContext.GetAuthenticationContext();

        Expression<Func<AccountActivationRequest, bool>> filter = x =>
            x.Email == accountActivationRequest.Email
            && x.ActivationKeyStatus == ActivationKeyStatus.Active;

        var alreadyExistsAccountActivationRequest = await repository.FindAsync(filter);

        if (alreadyExistsAccountActivationRequest is not null)
        {
            alreadyExistsAccountActivationRequest.ActivationKey =
                accountActivationRequest.ActivationKey;

            repository.UpdateState(alreadyExistsAccountActivationRequest);

            return alreadyExistsAccountActivationRequest;
        }
        else
        {
            repository.Add(accountActivationRequest);

            return accountActivationRequest;
        }
    }

    public async Task<AppUser> VerifyAccountActivationRequest(
        string email,
        string activationKey,
        string password
    )
    {
        var activationRequest = await GetActiveAccountActivationRequestForEmailAndKey(
            email: email,
            activationKey: activationKey
        );

        var user = await userRepository.GetUserByEmail(email);

        var expired = await ExpireActivationKey(activationRequest.Id);

        if (expired)
        {
            var activated = await userRepository.UpdateUserStatus(
                user.Id,
                Base.Domain.Enums.ActiveStatus.Active
            );

            if (activated)
            {
                return await userService.UpdateUserPassword(user.Id, password);
            }
            //else
            //{
            //    return ServiceResponse.BuildErrorResponse("Account activation failed.");
            //}
        }

        return default;
        //else
        //{
        //    return ServiceResponse.BuildErrorResponse("Account activation failed.");
        //}
    }

    private async Task<AccountActivationRequest> GetActiveAccountActivationRequestForEmailAndKey(
        string email,
        string activationKey
    )
    {
        Expression<Func<AccountActivationRequest, bool>> filter = x =>
            x.Email == email
            && x.ActivationKey == activationKey
            && x.ActivationKeyStatus == ActivationKeyStatus.Active;

        return await repository.FindAsync(filter);
    }

    private async Task<bool> ExpireActivationKey(string id)
    {
        var entity = await repository.FindAsync(id);
        entity.ActivationKeyStatus = ActivationKeyStatus.Expired;
        var res = await repository.UpdateAsync(entity);
        return res > 0;
    }

    public async Task<bool> BeAnExistingActivationKey(string activationKey)
    {
        Expression<Func<AccountActivationRequest, bool>> filter = x =>
            x.ActivationKey == activationKey && x.ActivationKeyStatus == ActivationKeyStatus.Active;

        return await repository.ExistAsync(filter);
    }

    #endregion
}
