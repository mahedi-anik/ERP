using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.System;

public class DashboardDetail : EntityBase
{
    public string DashboardId { get; set; }

    [ForeignKey(nameof(DashboardId))]
    public virtual Dashboard Dashboard { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Field { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;
}
