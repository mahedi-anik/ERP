using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Features;

public class AddFeatureModuleMapCommandHandler(
    ILogger<AddFeatureModuleMapCommandHandler> logger,
    AddFeatureModuleMapCommandValidator validator,
    IFeatureModuleMapRepository featureModuleMapRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<AddFeatureModuleMapCommand, ServiceResponse>
{
    #region Ctor

    #endregion

    #region Methods

    public async Task<ServiceResponse> Handle(
        AddFeatureModuleMapCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var claimPermission = AddFeatureModuleMapCommand.Map(command, authCtx);

            var result = await featureModuleMapRepository.InsertAsync(claimPermission);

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
