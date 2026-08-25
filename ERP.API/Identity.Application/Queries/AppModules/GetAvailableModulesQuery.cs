using Base.Application.DTOs.Requests;
using Identity.Application.DTOs.Responses;

namespace Identity.Application.Queries.AppModules;

public class GetAvailableModulesQuery : GenericDetailsPaginatedQueryBase<ModuleResponse>
{
    public string? OrganizationId { get; set; }
}
