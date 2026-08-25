using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.EntitySubscriptionSettings;

public class RemoveEntitySubscriptionSettingsCommandHandler(
    ILogger<RemoveEntitySubscriptionSettingsCommandHandler> logger,
    IValidator<RemoveEntitySubscriptionSettingsCommand> validator,
    IGenericRepository repository,
    IAuthenticationContextProvider securityContextProvider
) : IRequestHandler<RemoveEntitySubscriptionSettingsCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        RemoveEntitySubscriptionSettingsCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(
                instance: command,
                cancellation: cancellationToken
            );

            validationResult.EnsureValidation();

            var result = await repository.DeleteAsync<EntitySubscriptionSetting>(x =>
                x.SubscriberId == command.SubscriberId
                && x.SubscriberType == command.SubscriberType
                && command.EntitySubscriptionSegments.Select(x => x.EntityId).Contains(x.EntityId)
            );

            return ServiceResponse.BuildSuccessResponse(
                result: result,
                requestUri: securityContext.RequestUri.ToString()
            );
        }
        catch (Exception ex)
        {
            logger.LogError(exception: ex, message: "{Message}", args: ex.Message);

            throw;
        }
    }

    #endregion
}
