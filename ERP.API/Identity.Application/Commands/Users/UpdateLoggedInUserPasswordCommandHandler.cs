using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class UpdateLoggedInUserPasswordCommandHandler(
    ILogger<UpdateLoggedInUserPasswordCommandHandler> logger,
    UpdateLoggedInUserPasswordCommandValidator validator,
    UserService userService,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateLoggedInUserPasswordCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateLoggedInUserPasswordCommand request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var userId = authCtx.User.Id;

        var result = await userService.UpdateUserPassword(
            userId: userId,
            password: request.NewPassword
        );

        var userResponse = mapper.Map<UserResponse>(result);

        return ServiceResponse.BuildSuccessResponse(userResponse, authCtx.RequestUri);
        //}
        //catch (Exception ex)
        //{
        //    logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message, authenticationContextProvider.GetAuthenticationContext().RequestUri);
        //}
    }

    #endregion
}
