using Base.Application.DTOs.Responses;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingByOrganizationIdQuery
    : IRequest<QueryRecordResponse<OrganizationSettingResponse>>
{
    public string OrganizationId { get; set; } = string.Empty;
}
