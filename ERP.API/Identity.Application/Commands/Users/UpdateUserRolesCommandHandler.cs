using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Users;

public class UpdateUserRolesCommandHandler(
    ILogger<UpdateUserRolesCommandHandler> logger,
    UpdateUserRolesCommandValidator validator,
    IUserRepository userRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<UpdateUserRolesCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateUserRolesCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await userRepository.BeginTransactionAsync();

            var result = await userRepository.UpdateUserRoles(
                userId: command.UserId,
                roleNames: command.RoleNames
            );

            await userRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(result, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            await userRepository.RollbackAsync();

            throw;

            //return ServiceResponse.BuildErrorResponse(
            //    ex.Message,
            //    authenticationContextProvider.GetAuthenticationContext().RequestUri
            //);
        }
    }

    #endregion
}
