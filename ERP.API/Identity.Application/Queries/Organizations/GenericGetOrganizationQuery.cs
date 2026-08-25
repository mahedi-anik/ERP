using Base.Application.DTOs.Responses;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.Organizations;

public class GenericGetOrganizationQuery : IRequest<QueryRecordResponse<OrganizationResponse>>
{
    public string Id { get; set; } = string.Empty;
}
