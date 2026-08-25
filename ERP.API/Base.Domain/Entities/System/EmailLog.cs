using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.System;

public class EmailLog : EntityBase
{
    [Required]
    [StringLength(1000)]
    public string Recipients { get; set; }

    [StringLength(1000)]
    public string AdditionalRecipients { get; set; }

    [Required]
    [StringLength(300)]
    [Column(TypeName = "NVARCHAR(300)")]
    public string Subject { get; set; }

    public DateTime SendTime { get; set; } = DateTime.Now;

    public string ErrorResponse { get; set; }
}
