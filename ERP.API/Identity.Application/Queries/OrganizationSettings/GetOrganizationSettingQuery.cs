using Base.Application.DTOs.Responses;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingQuery
    : IRequest<QueryRecordResponse<OrganizationSettingResponse>>
{
    public string Id { get; set; } = string.Empty;
}
