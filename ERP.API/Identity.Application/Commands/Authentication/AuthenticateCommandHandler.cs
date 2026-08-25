using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Domain.Entities.Identity;
using Identity.Application.DTOs.Responses;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Authentication;

public class AuthenticateCommandHandler(
    ILogger<AuthenticateCommandHandler> logger,
    AuthenticateCommandValidator validator,
    IAuthTokenRepository repository,
    IRoleRepository roleRepository
) : IRequestHandler<AuthenticateCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        AuthenticateCommand command,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        validationResult.EnsureValidation();

        var user = await repository.Authenticate(
            userName: command.UserName,
            password: command.Password
        );
        if (user == null)
        {
            return ServiceResponse.BuildErrorResponse(
                "User name does match with password. please check"
            );
        }

        //var userResponse = UserResponse.Map(user);
        //var userRoleResponse = await _roleRepository.GetRolesByUserId(user.Id);
        //userResponse.Roles = userRoleResponse.Roles.Select(x => x.Name).ToArray();

        AuthToken authToken = await repository.GenerateAuthToken(user);

        AuthenticationResponse response = new()
        {
            //User = userResponse,
            AccessToken = authToken.AccessToken,
            ExpiresOn = authToken.ExpiresOn,
            RefreshToken = authToken.RefreshToken,
        };

        return ServiceResponse.BuildSuccessResponse(response);
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message);
        //}
    }

    #endregion
}
