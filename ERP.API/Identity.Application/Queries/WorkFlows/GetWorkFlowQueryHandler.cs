using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.WorkFlows;

public class GetWorkFlowQueryHandler(
    ILogger<GetWorkFlowQueryHandler> logger,
    GetWorkFlowQueryValidator validator,
    IAuthenticationContextProvider authenticationContext,
    IMapper mapper,
    IWorkFlowService wfService
) : IRequestHandler<GetWorkFlowQuery, QueryRecordResponse<WorkFlowResponse>>
{
    public async Task<QueryRecordResponse<WorkFlowResponse>> Handle(
        GetWorkFlowQuery query,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContext.GetAuthenticationContext();

        var result = await wfService.GetById(query.Id);

        var response = mapper.Map<WorkFlowResponse>(result);

        return QueryRecordResponse<WorkFlowResponse>.BuildSuccessResponse(
            result: response,
            requestUri: authCtx.RequestUri
        );
    }
}
