using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Features;

public class AddFeatureEndpointMapCommandHandler(
    ILogger<AddFeatureEndpointMapCommandHandler> logger,
    AddFeatureEndpointMapCommandValidator validator,
    IFeatureEndpointMapRepository featureRoleMapRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<AddFeatureEndpointMapCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        AddFeatureEndpointMapCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var claimPermission = AddFeatureEndpointMapCommand.Map(command, authCtx);

            var result = await featureRoleMapRepository.InsertAsync(claimPermission);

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
