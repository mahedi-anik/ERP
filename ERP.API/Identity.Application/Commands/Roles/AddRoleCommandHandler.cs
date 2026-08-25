using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Roles;

public class AddRoleCommandHandler(
    ILogger<AddRoleCommandHandler> logger,
    AddRoleCommandValidator validator,
    IRoleRepository roleRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<AddRoleCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddRoleCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var role = mapper.Map<AppRole>(command);

            await roleRepository.BeginTransactionAsync();

            await roleRepository.AddRole(role, command.Features);

            await roleRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(true, authCtx.RequestUri);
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
