using Base.Application.Extensions;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;

namespace Identity.Application.DTOs.Responses;

public class EntitySubscriptionSettingResponse
{
    public EntitySubscriptionSettingResponse(EntitySubscriptionSetting entitySubscriptionSetting)
    {
        ClassExtensions.MapProperties(source: entitySubscriptionSetting, destination: this);
    }

    public string Id { get; set; } = string.Empty;

    /// Referenced id of the subscriber. It can be an organization or a role.
    /// </summary>
    public string SubscriberId { get; set; } = string.Empty;

    /// <summary>
    /// Represents the type of the api which dictates its functionality.
    /// </summary>
    public EntityTypeEnum EntityType { get; set; }

    /// <summary>
    /// Id of the entity.
    /// </summary>
    public string EntityId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Avatar { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
