using Base.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class GetEntitySubscriptionSettingsQuery
    : GenericDetailsPaginatedQueryBase<EntitySubscriptionSetting>,
        IRequest<QueryRecordsResponse<EntitySubscriptionSettingResponse>>
{
    public string SubscriberId { get; set; } = string.Empty;

    public SubscriberType SubscriberType { get; set; } = SubscriberType.USER;

    public EntityTypeEnum EntityType { get; set; }
}
