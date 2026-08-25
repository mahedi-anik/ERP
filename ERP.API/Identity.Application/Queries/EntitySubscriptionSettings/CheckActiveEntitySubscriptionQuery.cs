using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class CheckActiveEntitySubscriptionQuery
    : IRequest<QueryRecordsResponse<ActiveEntitySubscriptionResponse>>
{
    /// <summary>
    /// For checking specific feature subscription settings for the user's role or organization.
    /// </summary>
    public string[] EntityIds { get; set; } = [];

    public EntityTypeEnum EntityType { get; set; }
}
