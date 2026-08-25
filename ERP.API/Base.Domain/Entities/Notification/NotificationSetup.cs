using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Notification;

public class NotificationSetup : EntityBase
{
    [Required]
    [StringLength(50)]
    public string Name { get; set; }

    public string For { get; set; }

    [Column(TypeName = "SMALLINT")]
    public NotificationSetupType Type { get; set; }

    public virtual List<NotificationSetupAction> Actions { get; set; }
}
