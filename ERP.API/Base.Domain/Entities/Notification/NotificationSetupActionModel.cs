using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Notification;

public class NotificationSetupActionModel : EntityBase
{
    public bool ForSMS { get; set; }

    public string SMSContent { get; set; }

    public bool ForEmail { get; set; }

    public string EmailSubject { get; set; }

    public string EmailBody { get; set; }

    public bool ForPush { get; set; }

    public string PushContent { get; set; }

    public string TargetRecipient { get; set; }

    public NotificationRecipientType TargetRecipientType { get; set; }

    public string AdditionalTargetRecipient { get; set; }

    public NotificationRecipientType? AdditionalTargetRecipientType { get; set; }

    public List<string> RecipientList { get; set; }

    public List<string> AdditionalRecipientList { get; set; }
}
