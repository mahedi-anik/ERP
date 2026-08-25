using Base.Domain.Enums;

namespace Identity.Application.DTOs;

public class EntitySubscriptionSegment
{
    public EntityTypeEnum EntityType { get; set; } = EntityTypeEnum.Organization;

    public string EntityId { get; set; } = string.Empty;
}
