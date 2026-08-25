using Accounting.Application.DTOs.Requests;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.JV;

public class GetJVsQueryHandler(
    ILogger<GetJVsQueryHandler> logger,
    GetJVsQueryValidator validator,
    IJVRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetJVsQuery, QueryRecordsResponse<TransactionRequest>>
{
    public async Task<QueryRecordsResponse<TransactionRequest>> Handle(
        GetJVsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetJVTransactions(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize,
                sortField: request.SortField,
                sortOrder: request.SortOrder
            );
            var transactionsResponse = mapper.Map<TransactionRequest[]>(result.transactions);

            return QueryRecordsResponse<TransactionRequest>.BuildSuccessResponse(
                count: result.Count,
                records: transactionsResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<TransactionRequest>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
