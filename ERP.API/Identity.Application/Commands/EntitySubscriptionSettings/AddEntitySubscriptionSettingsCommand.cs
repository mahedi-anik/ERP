using Base.Application.DTOs.Responses;
using Identity.Application.Commands.Bases;
using Identity.Application.DTOs;
using Identity.Application.Validators.Interfaces;
using MediatR;

namespace Identity.Application.Commands.EntitySubscriptionSettings;

public class AddEntitySubscriptionSettingsCommand
    : SubscriberBaseCommand,
        IHasEntitySubscriptionSegments,
        IRequest<ServiceResponse>
{
    /// <summary>
    /// Collection of entities that the subscriber wants to subscribe to.
    /// </summary>
    public EntitySubscriptionSegment[] EntitySubscriptionSegments { get; set; } = [];
}
