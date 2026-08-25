using Base.Application.DTOs.Bases;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.MasterData;

namespace Identity.Application.DTOs.Responses;

public class OrganizationResponse : EntityBaseResponse
{
    public OrganizationResponse() { }

    public OrganizationResponse(Organization organization)
    {
        ClassExtensions.MapProperties(organization, this);

        Features = organization.FeatureMaps.Select(x => x.FeatureId).ToArray();
    }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTime EffectiveDate { get; set; }

    public FileUploadResponse Avatar { get; set; } = new();

    public bool IsActive { get; set; } = true;

    public string[] Features { get; set; } = [];

    public OrganizationSettingResponse OrganizationSetting { get; set; }

    public ScheduleGenerationRuleResponse[] ScheduleGenerationRules { get; set; } = [];

    /// <summary>
    /// Represents subscription count for organizational entities.
    /// </summary>
    public FieldCount[] SubscriptionCounts { get; set; } = [];
}
