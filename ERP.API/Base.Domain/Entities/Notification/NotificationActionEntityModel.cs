using Base.Domain.Entities.System;

namespace Base.Domain.Entities.Notification;

public class NotificationActionEntityModel
{
    public NotificationSetupAction Action { get; set; }
    public ActionGroupFilterModel Filter { get; set; }
    public dynamic[] Params { get; set; }
}
