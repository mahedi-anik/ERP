using Base.Domain.Enums;

namespace Base.Application.Services.Interfaces;

public interface IEntitySubscriptionSettingValidationService
{
    Task<(string EntityId, bool hasPermission)[]> CheckActiveEntitySubscription(
        EntityTypeEnum entityType,
        string[] entityIds
    );

    Task<(bool entityRestrictionEnabled, bool hasPermission)> CheckUserEntitySubscription(
        EntityTypeEnum entityType,
        string[] userIds,
        string[] entityIds
    );
}
