namespace Base.Domain.Entities.Notification;

public class NotificationSetupModel
{
    public string Name { get; set; }

    public List<NotificationSetupActionModel> Actions { get; set; }
}
