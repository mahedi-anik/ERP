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
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Users;

public class GetUsersQueryHandler(
    ILogger<GetUsersQueryHandler> logger,
    GetUsersQueryValidator validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContext,
    IOrganizationalContextDataFilterService organizationalContextDataFilter,
    IMapper mapper
) : IRequestHandler<GetUsersQuery, QueryRecordsResponse<UserResponse>>
{
    public async Task<QueryRecordsResponse<UserResponse>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContext.GetAuthenticationContext();

        // Decide whether to include Member or not
        Func<IQueryable<AppUser>, IIncludableQueryable<AppUser, object>> includes = query =>
            query.Include(r => r.Organization).Include(i => i.UserRoles).ThenInclude(i => i.Role);

        var datafilters = await MapDataFilters(request);

        //var dbSet = genericRepository
        //    .GetAsQueryable<User>(predicate: datafilters)
        //    .Join(
        //        genericRepository.GetAsQueryable<Organization>(),
        //        user => user.OrganizationId,
        //        org => org.Id,
        //        (user, org) => user
        //    );

        var (Count, Records) = await genericRepository.FindManyAsync<AppUser>(
            dataFilters: datafilters,
            pageIndex: request.PageIndex,
            pageSize: request.PageSize,
            sortField: request.SortField,
            sortOrder: request.SortOrder,
            includes: includes
        //,dbset: dbSet
        );

        foreach (var record in Records)
        {
            // Filter out built-in roles
            record.UserRoles =
            [
                .. record.UserRoles.Where(x => !BuiltInRoles.AllRoles.Contains(x.RoleId)),
            ];
        }

        var response = mapper.Map<UserResponse[]>(Records);

        return QueryRecordsResponse<UserResponse>.BuildSuccessResponse(
            count: Count,
            records: response,
            requestUri: authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordsResponse<UserResponse>().BuildErrorResponse(Response.BuildErrorResponse().BuildExternalError(ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri));
        //}
    }

    private async Task<Expression<Func<AppUser, bool>>> MapDataFilters(GetUsersQuery query)
    {
        Expression<Func<AppUser, bool>> dataFilters = x =>
            x.Id != SeedDataConstants.UserId_SuperAdmin;

        if (query.SearchTerm is not null && !query.SearchTerm.IsNullOrBlank())
        {
            var keywords = query.SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            dataFilters = dataFilters.And(x =>
                keywords.All(kw => x.FirstName.ToLower().Contains(kw.ToLower()))
                || keywords.All(kw => x.LastName.ToLower().Contains(kw.ToLower()))
                || keywords.All(kw => x.UserName.ToLower().Contains(kw.ToLower()))
                || keywords.All(kw => x.Email.ToLower().Contains(kw.ToLower()))
                || keywords.All(kw => x.Organization.Name.ToLower().Contains(kw.ToLower()))
            //|| keywords.All(kw => x.Member.Name.ToLower().Contains(kw.ToLower()))
            );
        }

        if (query.IsActive.HasValue)
            dataFilters = dataFilters.And(x => x.IsActive == query.IsActive);

        dataFilters = await organizationalContextDataFilter.AddOrganizationalContextDataFilter(
            dataFilters: dataFilters,
            organizationId: query.OrganizationId
        );

        return dataFilters;
    }
}
