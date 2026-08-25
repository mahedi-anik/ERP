using System.Data;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.EntitySubscriptionSettings;

public class AddEntitySubscriptionSettingsCommandHandler(
    ILogger<AddEntitySubscriptionSettingsCommandHandler> logger,
    IValidator<AddEntitySubscriptionSettingsCommand> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository
) : IRequestHandler<AddEntitySubscriptionSettingsCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddEntitySubscriptionSettingsCommand command,
        CancellationToken cancellationToken
    )
    {
        var authContext = authenticationContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(
                instance: command,
                cancellation: cancellationToken
            );
            validationResult.EnsureValidation();

            // normalize the settings
            var settings = command
                .EntitySubscriptionSegments.Select(x => new EntitySubscriptionSetting()
                {
                    EntityId = x.EntityId,
                    EntityType = x.EntityType,
                    SubscriberId = command.SubscriberId,
                    SubscriberType = command.SubscriberType,
                })
                .ToArray();

            await genericRepository.BeginTransactionAsync();

            var new_settings_to_add = new List<EntitySubscriptionSetting>();

            foreach (var setting in settings)
            {
                await ValidateSubscriptionHolistic(setting);

                await Remove_Existing(command: command, setting: setting);

                new_settings_to_add.Add(setting);
            }

            if (new_settings_to_add.Count != 0)
                await genericRepository.InsertRangeAsync(new_settings_to_add);

            await genericRepository.CommitAsync();

            return ServiceResponse.BuildSuccessResponse(true, authContext.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(exception: ex, message: "{Message}", args: ex.Message);

            await genericRepository.RollbackAsync();

            throw;
        }
    }

    private async Task ValidateSubscriptionHolistic(EntitySubscriptionSetting setting)
    {
        switch (setting.SubscriberType)
        {
            case SubscriberType.USER:
            {
                await ValidateSubscriptionForUser(setting);
                break;
            }
            default:
                throw new ArgumentOutOfRangeException(
                    $"{setting.SubscriberType} not a valid value."
                );
        }
        await ValidateSubscriptionForUser(setting);
    }

    private async Task ValidateSubscriptionForUser(EntitySubscriptionSetting setting)
    {
        switch (setting.EntityType)
        {
            case EntityTypeEnum.Organization:
                {
                    // we are not checking for the user organization matching as our concept is an user can have access to multiple organizations.
                    // check if the User organization exists
                    var organization_exists = await genericRepository.ExistAsync<Organization>(x =>
                        x.Id == setting.EntityId
                    );

                    if (!organization_exists)
                        throw new DataException(s: $"{nameof(Organization)} doesn't exists.");
                }
                break;
            //case EntityTypeEnum.Member:
            //    {
            //        var user = await genericRepository.FindAsync<AppUser>(x =>
            //            x.Id == setting.SubscriberId
            //        );

            //        // check if the interest exists to the roles organization
            //        var member_exists = await genericRepository.ExistAsync<Member>(x =>
            //            x.Id == setting.EntityId && x.OrganizationId == user.OrganizationId
            //        );

            //        if (!member_exists)
            //            throw new DataException(
            //                s: $"{nameof(Member)} doesn't belong to the {nameof(AppUser)}'s {nameof(Organization)}."
            //            );
            //    }
            //    break;
            default:
                break;
        }
    }

    private async Task Remove_Existing(
        AddEntitySubscriptionSettingsCommand command,
        EntitySubscriptionSetting setting
    )
    {
        await genericRepository.DeleteAsync<EntitySubscriptionSetting>(x =>
            x.SubscriberId == command.SubscriberId
            && x.SubscriberType == setting.SubscriberType
            && x.EntityId == setting.EntityId
            && x.EntityType == setting.EntityType
        );
    }

    #endregion
}
