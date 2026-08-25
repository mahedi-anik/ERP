using Base.Application.DTOs.Responses;
using Identity.Application.Commands.Bases;
using Identity.Application.DTOs;
using Identity.Application.Validators.Interfaces;
using MediatR;

namespace Identity.Application.Commands.EntitySubscriptionSettings;

/// <summary>
/// Removes multiple Entity subscription settings for a subscriber. The subscriber can be an organization or a role.
/// </summary>
public class RemoveEntitySubscriptionSettingsCommand
    : SubscriberBaseCommand,
        IHasEntitySubscriptionSegments,
        IRequest<ServiceResponse>
{
    /// <summary>
    /// Collection of entities that the subscriber wants to subscribe to.
    /// </summary>
    public EntitySubscriptionSegment[] EntitySubscriptionSegments { get; set; } = [];
}
