using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Identity;

public class EntitySubscriptionSetting : EntityBase
{
    /// Referenced id of the subscriber. It can be an organization/role/user.
    public string SubscriberId { get; set; } = string.Empty;

    /// Type of the subscriber.
    public SubscriberType SubscriberType { get; set; } = SubscriberType.USER;

    public string EntityId { get; set; }

    public EntityTypeEnum EntityType { get; set; }
}
