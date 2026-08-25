using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Notification;

public class NotificationTemplate : EntityBase
{
    [StringLength(200)]
    public string Header { get; set; }

    [Required]
    public string Content { get; set; }

    [Column(TypeName = "SMALLINT")]
    public NotificationType Type { get; set; }
}
