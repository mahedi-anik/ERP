using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.System;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Notification;

public class ReminderTemplate
{
    public FilterData PostponeCondition { get; set; }

    public decimal? TriggerInterval { get; set; }

    [Column(TypeName = "SMALLINT")]
    public TimeIntervalType? TriggerIntervalType { get; set; }

    public TimeSpan? ReminderTime { get; set; }

    // Recurrence settings
    public bool? IsRecurring { get; set; }

    public decimal? RecurrenceInterval { get; set; }

    [Column(TypeName = "SMALLINT")]
    public TimeIntervalType? RecurrenceIntervalType { get; set; }
}
