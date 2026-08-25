using System.Linq.Expressions;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.MasterData;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Organizations;

public class GetOrganizationsUsageStatisticsQueryHandler(
    ILogger<GetOrganizationsUsageStatisticsQueryHandler> logger,
    IValidator<GetOrganizationsUsageStatisticsQuery> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository repository
)
    : IRequestHandler<
        GetOrganizationsUsageStatisticsQuery,
        QueryRecordsResponse<OrganizationUsageStatisticsResponse>
    >
{
    #region Methods

    public async Task<QueryRecordsResponse<OrganizationUsageStatisticsResponse>> Handle(
        GetOrganizationsUsageStatisticsQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        //try
        //{
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var datafilters = MapDataFilters(query);

        var organizations = await repository.FindManyAsync(
            dataFilters: datafilters,
            pageIndex: query.PageIndex,
            pageSize: query.PageSize,
            sortOrder: query.SortOrder,
            sortField: query.SortField
        );

        var responses = new List<OrganizationUsageStatisticsResponse>();

        if (organizations.Count > 0)
        {
            var organizationIds = organizations.Records.Select(x => x.Id).ToArray();

            var (_, Records) = await repository.FindAllAsync<OrganizationUsageStatistics>(
                dataFilters: x => organizationIds.Contains(x.OrganizationId)
            );

            foreach (var organization in organizations.Records)
            {
                var organizationId = organization.Id;
                var organizationUsageStatistics = Records.FindAll(x =>
                    x.OrganizationId == organizationId
                );

                var response = new OrganizationUsageStatisticsResponse(organization);

                if (organizationUsageStatistics is not null)
                    response.SubscriptionCounts = organizationUsageStatistics
                        .Select(x => new FieldCount(x.FieldName, x.FieldCount))
                        .ToArray();

                responses.Add(response);
            }
        }

        return QueryRecordsResponse<OrganizationUsageStatisticsResponse>.BuildSuccessResponse(
            count: organizations.Count,
            records: [.. responses],
            requestUri: securityContext.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, "{Message}", ex.Message);

        //    return Response.BuildQueryRecordsResponse<OrganizationUsageStatisticsResponse>().BuildErrorResponse(
        //        errors: ErrorResponse.BuildExternalError(ex.Message),
        //        requestUri: securityContext.RequestUri.ToString());
        //}
    }

    private Expression<Func<Organization, bool>> MapDataFilters(
        GetOrganizationsUsageStatisticsQuery query
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        Expression<Func<Organization, bool>> dataFilters = null;

        if (query.SearchTerm is not null && !query.SearchTerm.IsNullOrBlank())
        {
            var keywords = query.SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            dataFilters = dataFilters.And(x =>
                keywords.All(kw => x.Name.ToLower().Contains(kw.ToLower()))
            );
        }

        // only super admins can view statistics for all organizations
        if (securityContext.IsSuperAdminUser())
        {
            if (query.OrganizationIds is not null && query.OrganizationIds.Length != 0)
            {
                dataFilters = dataFilters.And(x => query.OrganizationIds.Contains(x.Id));
            }
        }
        else
        {
            // if user is not super admin only the user's own organization is allowed to be viewed
            var organizationId = securityContext.User.OrganizationId;
            dataFilters = dataFilters.And(x => x.Id == organizationId);
        }

        return dataFilters;
    }

    #endregion
}
