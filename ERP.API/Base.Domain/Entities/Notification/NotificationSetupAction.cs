using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Notification;

public class NotificationSetupAction : EntityBase
{
    public string SetupId { get; set; }

    [ForeignKey(nameof(SetupId))]
    public NotificationSetup Setup { get; set; }

    public int ActionId { get; set; }

    public bool ForSMS { get; set; } = false;

    public string SMSTemplateId { get; set; }

    [ForeignKey(nameof(SMSTemplateId))]
    public NotificationTemplate SMSTemplate { get; set; }

    [StringLength(160)]
    public string SMSContent { get; set; }

    public bool ForEmail { get; set; } = false;

    public string EmailTemplateId { get; set; }

    [ForeignKey(nameof(EmailTemplateId))]
    public NotificationTemplate EmailTemplate { get; set; }

    [StringLength(200)]
    public string EmailSubject { get; set; }

    public string EmailBody { get; set; }

    public bool ForPush { get; set; } = false;

    public string PushTemplateId { get; set; }

    [ForeignKey(nameof(PushTemplateId))]
    public NotificationTemplate PushTemplate { get; set; }

    [StringLength(200)]
    public string PushContent { get; set; }

    [Required]
    [StringLength(50)]
    public string TargetRecipient { get; set; }

    [Column(TypeName = "SMALLINT")]
    public NotificationRecipientType TargetRecipientType { get; set; }

    [StringLength(50)]
    public string AdditionalTargetRecipient { get; set; }

    [Column(TypeName = "SMALLINT")]
    public NotificationRecipientType? AdditionalTargetRecipientType { get; set; }

    public ReminderTemplate ReminderSettings { get; set; }
}
