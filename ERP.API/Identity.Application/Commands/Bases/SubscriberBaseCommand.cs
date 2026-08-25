using Base.Domain.Enums;

namespace Identity.Application.Commands.Bases;

public class SubscriberBaseCommand
{
    /// <summary>
    /// Id of the subscriber. It can be either an OrganizationId or a RoleId.
    /// </summary>
    public string SubscriberId { get; set; } = string.Empty;

    /// <summary>
    /// Type of the subscriber.
    /// </summary>
    public SubscriberType SubscriberType { get; set; } = SubscriberType.USER;
}
