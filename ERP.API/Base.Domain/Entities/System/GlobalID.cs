using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.System;

public class GlobalID : EntityBase
{
    [Column(TypeName = "varchar(50)")]
    public string ObjectId { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string ItemId { get; set; }

    public int? IdForYear { get; set; }

    public int? IdForMonth { get; set; }

    public int? IdForDate { get; set; }

    public int CurrentId { get; set; }
}
