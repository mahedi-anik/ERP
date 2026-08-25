using System.Linq.Expressions;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Roles;

public class GetRolesQueryHandler(
    ILogger<GetRolesQueryHandler> logger,
    GetRolesQueryValidator validator,
    IGenericRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IOrganizationalContextDataFilterService organizationalContextDataFilter,
    IMapper mapper //using automapper as organizationName is mapped
) : IRequestHandler<GetRolesQuery, QueryRecordsResponse<RoleResponse>>
{
    public async Task<QueryRecordsResponse<RoleResponse>> Handle(
        GetRolesQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var datafilters = await MapDataFilters(request);

        // Decide whether to include Member or not
        Func<IQueryable<AppRole>, IIncludableQueryable<AppRole, object>> includes = query =>
            query.Include(r => r.Organization);

        var (Count, Records) = await repository.FindManyAsync(
            dataFilters: datafilters,
            pageIndex: request.PageIndex,
            pageSize: request.PageSize,
            sortField: request.SortField,
            sortOrder: request.SortOrder,
            includes: includes
        );

        var response = mapper.Map<RoleResponse[]>(Records);

        return QueryRecordsResponse<RoleResponse>.BuildSuccessResponse(
            count: Count,
            records: response,
            requestUri: authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordsResponse<Role>().BuildErrorResponse(Response.BuildErrorResponse().BuildExternalError(ex.Message, authenticationContext.GetAuthenticationContext().RequestUri));
        //}
    }

    private async Task<Expression<Func<AppRole, bool>>> MapDataFilters(GetRolesQuery query)
    {
        Expression<Func<AppRole, bool>> dataFilters = x => !BuiltInRoles.AllRoles.Contains(x.Id);

        if (query.SearchTerm is not null && !query.SearchTerm.IsNullOrBlank())
        {
            var keywords = query.SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            dataFilters = dataFilters.And(x =>
                keywords.All(kw => x.Name.ToLower().Contains(kw.ToLower()))
                || keywords.All(kw => x.Organization.Name.ToLower().Contains(kw.ToLower()))
            );
        }

        dataFilters = await organizationalContextDataFilter.AddOrganizationalContextDataFilter(
            dataFilters: dataFilters,
            organizationId: query.OrganizationId
        );

        return dataFilters;
    }
}
