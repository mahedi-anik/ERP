using Base.Domain.Enums;

namespace Base.Application.Helpers.Interfaces;

public interface IEntitySubscriptionSettingHelper
{
    Task<string[]> GetSubscribedEntityIdsAsync(EntityTypeEnum entityType);
}
