using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.Workflows;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowStatusesQueryHandler(
    ILogger<GetWorkFlowStatusesQueryHandler> logger,
    GetWorkFlowStatusesQueryValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IWorkFlowTranService workFlowTranService
) : IRequestHandler<GetWorkFlowStatusesQuery, QueryRecordsResponse<WorkFlowStatus>>
{
    #region Methods

    #region Handle

    public async Task<QueryRecordsResponse<WorkFlowStatus>> Handle(
        GetWorkFlowStatusesQuery query,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var result = await workFlowTranService.GetWFStatusesAsync(
            moduleId: query.ModuleId,
            subModuleId: query.SubModuleId
        );

        return QueryRecordsResponse<WorkFlowStatus>.BuildSuccessResponse(
            count: result.Count,
            records: [.. result],
            requestUri: authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordsResponse<WorkFlow>().BuildErrorResponse(Response.BuildErrorResponse().BuildExternalError(ex.Message, authenticationContext.GetAuthenticationContext().RequestUri));
        //}
    }

    #endregion

    #endregion
}
