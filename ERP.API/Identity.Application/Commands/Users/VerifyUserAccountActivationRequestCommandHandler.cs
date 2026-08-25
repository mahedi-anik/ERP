using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class VerifyUserAccountActivationRequestCommandHandler(
    ILogger<SendUserAccountActivationRequestCommandHandler> logger,
    VerifyUserAccountActivationRequestCommandValidator validator,
    IAccountActivationRequestRepository accountActivationRequest,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<VerifyUserAccountActivationRequestCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        VerifyUserAccountActivationRequestCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var result = await accountActivationRequest.VerifyAccountActivationRequest(
                email: command.Email,
                activationKey: command.ActivationKey,
                password: command.Password
            );

            var userResponse = mapper.Map<UserResponse>(result);

            return ServiceResponse.BuildSuccessResponse(userResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(
                ex.Message,
                authenticationContextProvider.GetAuthenticationContext().RequestUri
            );
        }
    }

    #endregion
}
