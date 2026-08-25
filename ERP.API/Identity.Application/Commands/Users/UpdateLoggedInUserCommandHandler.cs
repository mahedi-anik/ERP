using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using FluentValidation;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class UpdateLoggedInUserCommandHandler(
    ILogger<UpdateLoggedInUserCommandHandler> logger,
    IValidator<UpdateLoggedInUserCommand> validator,
    IUserRepository userRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateLoggedInUserCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateLoggedInUserCommand command,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var userId = authCtx.User.Id;

        var user = await userRepository.FindAsync(userId);

        mapper.Map(command, user); // Excluding Email. Email is not allowed to be updated.

        var result = await userRepository.UpdateUser(user, []);

        var userResponse = mapper.Map<UserResponse>(result);

        return ServiceResponse.BuildSuccessResponse(userResponse, authCtx.RequestUri);
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message);
        //}
    }

    #endregion
}
