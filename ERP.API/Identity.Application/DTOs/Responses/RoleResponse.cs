using Base.Application.DTOs.Bases;

namespace Identity.Application.DTOs.Responses;

public class RoleResponse : EntityBaseResponse
{
    public string Name { get; set; } = string.Empty;

    public string OrganizationName { get; set; } = string.Empty;

    public string OrganizationId { get; set; } = string.Empty;

    public string[] Features { get; set; } = [];
}
