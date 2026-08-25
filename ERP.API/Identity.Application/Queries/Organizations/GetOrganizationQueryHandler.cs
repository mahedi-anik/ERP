using Base.Application.DTOs.Responses;
using Base.Application.Providers.Interfaces;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Organizations;

public class GetOrganizationQueryHandler(
    ILogger<GetOrganizationQueryHandler> logger,
    IAuthenticationContextProvider securityContextProvider,
    GenericGetOrganizationQueryHandler genericGetOrganizationQueryHandler
) : IRequestHandler<GetOrganizationQuery, QueryRecordResponse<OrganizationResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<OrganizationResponse>> Handle(
        GetOrganizationQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        //try
        //{
        return await genericGetOrganizationQueryHandler.Handle(
            query: new GenericGetOrganizationQuery { Id = query.Id },
            cancellationToken: cancellationToken
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, "{Message}", ex.Message);

        //    return Response.BuildQueryRecordResponse<OrganizationUsageStatisticsResponse>().BuildErrorResponse(
        //        errors: ErrorResponse.BuildExternalError(ex.Message),
        //        requestUri: securityContext.RequestUri.ToString());
        //}
    }

    #endregion
}
