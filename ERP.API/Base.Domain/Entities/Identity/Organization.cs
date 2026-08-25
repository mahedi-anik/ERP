using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class Organization : AuditableEntityBase
{
    public string Name { get; set; } = string.Empty;

    public string Avatar { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTime EffectiveDate { get; set; }

    public virtual OrganizationSetting OrganizationSetting { get; set; }

    public virtual ICollection<OrganizationFeatureMap> FeatureMaps { get; set; } = [];

    public virtual ICollection<OrganizationScheduleGenerationRule> ScheduleGenerationRules { get; set; } =
        [];
}
