using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class SendUserAccountActivationRequestCommandHandler(
    ILogger<SendUserAccountActivationRequestCommandHandler> logger,
    SendUserAccountActivationRequestCommandValidator validator,
    IAccountActivationRequestRepository accountActivationRequest,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<SendUserAccountActivationRequestCommand, ServiceResponse>
{
    #region Fields
    private readonly IAccountActivationRequestRepository _accountActivationRequest =
        accountActivationRequest;

    #endregion
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        SendUserAccountActivationRequestCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var accountActivationRequest = SendUserAccountActivationRequestCommand.Map(command);

            var result = await _accountActivationRequest.CreateAccountActivationRequest(
                accountActivationRequest
            );

            return ServiceResponse.BuildSuccessResponse(result, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }

    #endregion
}
