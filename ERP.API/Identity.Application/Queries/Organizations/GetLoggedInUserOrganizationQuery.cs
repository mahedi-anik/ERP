using Base.Application.DTOs.Responses;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.Organizations;

public class GetLoggedInUserOrganizationQuery
    : IRequest<QueryRecordResponse<OrganizationResponse>> { }
