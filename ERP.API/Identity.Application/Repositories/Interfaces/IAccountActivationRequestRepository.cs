using Base.Domain.Entities.Identity;
using Identity.Domain.Entities;

namespace Identity.Application.Repositories.Interfaces;

public interface IAccountActivationRequestRepository
{
    Task<bool> BeAnExistingActivationKey(string activationKey);

    Task<AccountActivationRequest> CreateAccountActivationRequest(
        AccountActivationRequest accountActivationRequest
    );

    Task<AppUser> VerifyAccountActivationRequest(
        string email,
        string activationKey,
        string password
    );
}
