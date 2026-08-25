using System.Linq.Expressions;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Workflows;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowsQueryHandler(
    ILogger<GetWorkFlowsQueryHandler> logger,
    GetWorkFlowsQueryValidator validator,
    IGenericRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper //using automapper as organizationName is mapped
) : IRequestHandler<GetWorkFlowsQuery, QueryRecordsResponse<WorkFlowResponse>>
{
    public async Task<QueryRecordsResponse<WorkFlowResponse>> Handle(
        GetWorkFlowsQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var datafilters = MapDataFilters(request);

        // Decide whether to include Member or not
        //Func<IQueryable<WorkFlow>, IIncludableQueryable<WorkFlow, object>> includes = query =>
        //    query.Include(r => r.ModuleId);

        var (Count, Records) = await repository.FindManyAsync(
            dataFilters: datafilters,
            pageIndex: request.PageIndex,
            pageSize: request.PageSize,
            includes: null
        );

        var response = mapper.Map<WorkFlowResponse[]>(Records);

        return QueryRecordsResponse<WorkFlowResponse>.BuildSuccessResponse(
            count: Count,
            records: response,
            requestUri: authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordsResponse<WorkFlow>().BuildErrorResponse(Response.BuildErrorResponse().BuildExternalError(ex.Message, authenticationContext.GetAuthenticationContext().RequestUri));
        //}
    }

    private Expression<Func<WorkFlow, bool>> MapDataFilters(GetWorkFlowsQuery query)
    {
        Expression<Func<WorkFlow, bool>> dataFilters = null;

        if (query.SearchTerm is not null && !query.SearchTerm.IsNullOrBlank())
        {
            var keywords = query.SearchTerm.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            dataFilters = dataFilters.And(x =>
                keywords.All(kw => x.Name.ToLower().Contains(kw.ToLower()))
            );
        }

        var securityContext = authenticationContextProvider.GetAuthenticationContext();

        //if (!query.OrganizationId.IsNullOrBlank())
        //{
        //    var organizationId = query.OrganizationId;

        //    dataFilters = dataFilters.And(x => x.OrganizationId == organizationId);
        //}
        //// if user is not super admin only the user's own organization is allowed to be viewed
        //else if (!securityContext.IsSuperAdminUser())
        //{
        //    var organizationId = securityContext.User.OrganizationId;

        //    dataFilters = dataFilters.And(x => x.OrganizationId == organizationId);
        //}

        return dataFilters;
    }
}
