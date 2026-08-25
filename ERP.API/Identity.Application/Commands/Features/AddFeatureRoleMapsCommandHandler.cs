using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Features;

public class AddFeatureRoleMapsCommandHandler(
    ILogger<AddFeatureRoleMapsCommandHandler> logger,
    AddFeatureRoleMapsCommandValidator validator,
    IFeatureRoleMapRepository featureRoleMapRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<AddFeatureRoleMapsCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddFeatureRoleMapsCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var featureRoleMaps = command
                .Features.Select(x => new FeatureRoleMap()
                {
                    RoleId = command.RoleId,
                    FeatureId = x,
                })
                .ToList();

            await featureRoleMapRepository.DeleteAsync(x =>
                x.RoleId == command.RoleId && command.Features.Contains(x.FeatureId)
            );

            var result = await featureRoleMapRepository.InsertRangeAsync(featureRoleMaps);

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
