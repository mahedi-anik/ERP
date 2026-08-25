using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.WorkFlowTransactions;

public class GetWorkFlowTransactionForUserQueryHandler(
    ILogger<GetWorkFlowTransactionForUserQueryHandler> logger,
    GetWorkFlowTransactionForUserQueryValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IWorkFlowService _wfService,
    IWorkFlowTranService workFlowTranService
)
    : IRequestHandler<
        GetWorkFlowTransactionForUserQuery,
        QueryRecordResponse<WorkFlowForUserResponse>
    >
{
    #region Methods

    #region Handle

    public async Task<QueryRecordResponse<WorkFlowForUserResponse>> Handle(
        GetWorkFlowTransactionForUserQuery query,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var wfTran = await workFlowTranService.GetWFTransactionPendingToUser(query);
        var currWFStep = await _wfService.GetCurrentWFStep(query);
        //var nextWFStep = await _wfService.GetNextWFStep(query, true);
        var WFTranHistory = await workFlowTranService.GetWFTranHistoryAsync(query);

        var response = new WorkFlowForUserResponse
        {
            wfTran = wfTran,
            WFActions = currWFStep?.WFActions ?? [],
            WFTranHistory = WFTranHistory,
        };

        return QueryRecordResponse<WorkFlowForUserResponse>.BuildSuccessResponse(
            result: response,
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
