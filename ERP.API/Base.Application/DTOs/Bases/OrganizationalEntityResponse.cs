using Base.Application.DTOs.Responses;

namespace Base.Application.DTOs.Bases;

public class OrganizationalEntityResponse : AuditableEntityResponse
{
    public string OrganizationId { get; set; } = string.Empty;

    public EntityMinimalResponse Organization { get; set; } = new();
}
