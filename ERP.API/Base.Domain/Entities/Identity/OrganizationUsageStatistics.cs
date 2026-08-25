using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Identity;

public class OrganizationUsageStatistics : EntityBase
{
    public string OrganizationId { get; set; } = string.Empty;

    public string FieldName { get; set; } = string.Empty;

    public int FieldCount { get; set; }
}