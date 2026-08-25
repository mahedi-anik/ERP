using Base.Application.DTOs.Responses;
using Base.Application.Providers.Interfaces;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Organizations;

public class GetLoggedInUserOrganizationQueryHandler(
    ILogger<GetLoggedInUserOrganizationQueryHandler> logger,
    IAuthenticationContextProvider securityContextProvider,
    GenericGetOrganizationQueryHandler genericGetOrganizationQueryHandler
) : IRequestHandler<GetLoggedInUserOrganizationQuery, QueryRecordResponse<OrganizationResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<OrganizationResponse>> Handle(
        GetLoggedInUserOrganizationQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        //try
        //{
        var organizationId = securityContext.User.OrganizationId;

        var result = await genericGetOrganizationQueryHandler.Handle(
            query: new GenericGetOrganizationQuery { Id = organizationId },
            cancellationToken: cancellationToken
        );

        return result;
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, "{Message}", ex.Message);

        //    return Response.BuildQueryRecordResponse<OrganizationResponse>().BuildErrorResponse(
        //        errors: ErrorResponse.BuildExternalError(ex.Message),
        //        requestUri: securityContext.RequestUri.ToString());
        //}
    }

    #endregion
}
