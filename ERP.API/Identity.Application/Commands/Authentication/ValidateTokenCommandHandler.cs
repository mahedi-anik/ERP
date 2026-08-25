using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Authentication;

public class ValidateTokenCommandHandler(
    ILogger<ValidateTokenCommandHandler> logger,
    ValidateTokenCommandValidator validator,
    IAuthTokenRepository repository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<ValidateTokenCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        ValidateTokenCommand command,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        validationResult.EnsureValidation();

        var result = await repository.ValidateToken(command.RefreshToken);

        var authCtx = authenticationContextProvider.GetAuthenticationContext();
        return ServiceResponse.BuildSuccessResponse(result, authCtx.RequestUri);
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri);
        //}
    }

    #endregion
}
