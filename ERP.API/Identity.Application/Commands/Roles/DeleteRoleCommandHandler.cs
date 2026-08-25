using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Roles;

public class DeleteRoleCommandHandler(
    ILogger<DeleteRoleCommandHandler> logger,
    DeleteRoleCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IRoleRepository roleRepository,
    IFeatureRoleMapRepository featureRoleMapRepository
) : IRequestHandler<DeleteRoleCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        DeleteRoleCommand command,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        await roleRepository.DeleteByIdAsync(id: command.Id);

        await featureRoleMapRepository.DeleteAsync(x => x.RoleId == command.Id);

        return ServiceResponse.BuildSuccessResponse(true, authCtx.RequestUri);
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return ServiceResponse.BuildErrorResponse(ex.Message);
        //}
    }

    #endregion
}
