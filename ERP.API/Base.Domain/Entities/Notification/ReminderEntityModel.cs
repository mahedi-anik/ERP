using Base.Domain.Entities.System;

namespace Base.Domain.Entities.Notification;

public class ReminderEntityModel
{
    public Reminder Reminder { get; set; }
    public ActionGroupFilterModel Filter { get; set; }
    public dynamic[] Params { get; set; }
}
