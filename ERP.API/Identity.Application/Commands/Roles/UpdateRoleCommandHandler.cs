using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.DTOs.Responses;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Roles;

public class UpdateRoleCommandHandler(
    ILogger<UpdateRoleCommandHandler> logger,
    UpdateRoleCommandValidator validator,
    IRoleRepository roleRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateRoleCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateRoleCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            await roleRepository.BeginTransactionAsync();

            var result = await roleRepository.UpdateRole(command.Id, command.Features);

            await roleRepository.CommitAsync();

            var response = mapper.Map<RoleResponse>(result);

            return ServiceResponse.BuildSuccessResponse(response, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            await roleRepository.RollbackAsync();
            logger.LogError(ex, ex.Message);

            //return ServiceResponse.BuildErrorResponse(ex.Message);
            throw;
        }
    }

    #endregion
}
