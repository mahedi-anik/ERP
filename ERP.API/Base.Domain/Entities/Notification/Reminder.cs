using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Notification;

public class Reminder : EntityBase
{
    public string SetupActionId { get; set; }

    [ForeignKey(nameof(SetupActionId))]
    public NotificationSetupAction SetupAction { get; set; }

    public string SourceId { get; set; }

    public DateTime AddedOn { get; set; } = DateTime.Now;

    public DateTime? LastExecutedOn { get; set; }

    public bool IsCompleted { get; set; } = false;
}
