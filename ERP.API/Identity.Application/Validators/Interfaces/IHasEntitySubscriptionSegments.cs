using Identity.Application.DTOs;

namespace Identity.Application.Validators.Interfaces;

public interface IHasEntitySubscriptionSegments
{
    EntitySubscriptionSegment[] EntitySubscriptionSegments { get; set; }
}
