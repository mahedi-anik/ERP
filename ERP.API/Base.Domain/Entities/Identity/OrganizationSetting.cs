using Base.Domain.Entities.Base;
using Base.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.Identity;

public class OrganizationSetting : EntityBase
{
    public string OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public virtual Organization Organization { get; set; }

    public ScheduleGenerationMode ScheduleGenerationMode { get; set; }
}