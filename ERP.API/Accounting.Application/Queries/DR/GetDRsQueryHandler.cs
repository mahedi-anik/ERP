using Accounting.Application.DTOs.Requests;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.DR;

public class GetDRsQueryHandler(
    ILogger<GetDRsQueryHandler> logger,
    GetDRsQueryValidator validator,
    IDRRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetDRsQuery, QueryRecordsResponse<TransactionRequest>>
{
    public async Task<QueryRecordsResponse<TransactionRequest>> Handle(
        GetDRsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetDRTransactions(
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
