using System.Linq.Expressions;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Organizations;

public class GetOrganizationsQueryHandler(
    ILogger<GetOrganizationsQueryHandler> logger,
    IValidator<GetOrganizationsQuery> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository
) : IRequestHandler<GetOrganizationsQuery, QueryRecordsResponse<OrganizationResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<OrganizationResponse>> Handle(
        GetOrganizationsQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        //try
        //{
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var datafilters = MapDataFilters(query);

        var (Count, Records) = await genericRepository.FindManyAsync(
            dataFilters: datafilters,
            pageIndex: query.PageIndex,
            pageSize: query.PageSize,
            sortOrder: query.SortOrder,
            sortField: query.SortField
        );

        var responses = new List<OrganizationResponse>();

        if (Count > 0)
        {
            foreach (var record in Records)
            {
                var response = new OrganizationResponse(record);

                responses.Add(response);
            }
        }

        return QueryRecordsResponse<OrganizationResponse>.BuildSuccessResponse(
            count: Count,
            records: [.. responses],
            requestUri: securityContext.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, "{Message}", ex.Message);

        //    return Response.BuildQueryRecordsResponse<OrganizationResponse>().BuildErrorResponse(
        //        errors: ErrorResponse.BuildExternalError(ex.Message),
        //        requestUri: securityContext.RequestUri.ToString());
        //}
    }

    private Expression<Func<Organization, bool>> MapDataFilters(GetOrganizationsQuery query)
    {
        Expression<Func<Organization, bool>> dataFilters = null;

        if (!query.Id.IsNullOrBlank())
            dataFilters = dataFilters.And(x => x.Id == query.Id);
        else
            dataFilters = dataFilters.And(x =>
                x.Id != SeedDataConstants.Organization_ID_SuperOrganization
            );

        if (query.SearchTerm is not null && !query.SearchTerm.IsNullOrBlank())
        {
            var keywords = query.SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            dataFilters = dataFilters.And(x =>
                keywords.All(kw => x.Name.ToLower().Contains(kw.ToLower()))
            );
        }

        if (query.FromDate.HasValue)
            dataFilters = dataFilters.And(x => x.CreatedDate >= query.FromDate);

        if (query.ToDate.HasValue)
            dataFilters = dataFilters.And(x => x.CreatedDate <= query.ToDate.Value.GetEndOfDay());

        if (query.IsActive.HasValue)
            dataFilters = dataFilters.And(x => x.IsActive == query.IsActive);

        var securityContext = securityContextProvider.GetAuthenticationContext();

        // if user is not super admin only the user's own organization is allowed to be viewed
        if (!securityContext.IsSuperAdminUser())
        {
            var organizationId = securityContext.User.OrganizationId;

            dataFilters = dataFilters.And(x => x.Id == organizationId);
        }

        return dataFilters;
    }

    #endregion
}
