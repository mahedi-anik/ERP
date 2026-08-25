using System.Linq.Expressions;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.MasterData;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Organizations;

public class GetOrganizationStatusCountsQueryHandler(
    ILogger<GetOrganizationStatusCountsQueryHandler> logger,
    IValidator<GetOrganizationStatusCountsQuery> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericActiveInactiveFieldCountService activeInactiveFieldCountService
) : IRequestHandler<GetOrganizationStatusCountsQuery, QueryRecordsResponse<FieldCount>>
{
    #region Methods

    public async Task<QueryRecordsResponse<FieldCount>> Handle(
        GetOrganizationStatusCountsQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        //try
        //{
        var validationResult = await validator.ValidateAsync(query);
        validationResult.EnsureValidation();

        var dataFilters = MapDataFilters(query: query);

        var response =
            await activeInactiveFieldCountService.GetActiveInactiveFieldCounts<Organization>(
                dataFilters: dataFilters,
                activeFieldName: nameof(Organization.IsActive)
            );

        return QueryRecordsResponse<FieldCount>.BuildSuccessResponse(
            count: response.Length,
            records: response,
            requestUri: securityContext.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, "{Message}", ex.Message);

        //    return Response.BuildQueryRecordsResponse<FieldCount>().BuildErrorResponse(
        //        errors: ErrorResponse.BuildExternalError(ex.Message),
        //        requestUri: securityContext.RequestUri.ToString());
        //}
    }

    private Expression<Func<Organization, bool>> MapDataFilters(
        GetOrganizationStatusCountsQuery query
    )
    {
        Expression<Func<Organization, bool>> dataFilters = null;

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
