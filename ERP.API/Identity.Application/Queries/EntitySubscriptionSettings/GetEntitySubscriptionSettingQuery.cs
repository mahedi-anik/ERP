using Base.Application.DTOs.Responses;
using Base.Application.Validators.Interface;
using Base.Domain.Entities.Identity;
using MediatR;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class GetEntitySubscriptionSettingQuery
    : IHasEntityPermission,
        IRequest<QueryRecordResponse<EntitySubscriptionSetting>>
{
    public string Id { get; set; } = string.Empty;
}
