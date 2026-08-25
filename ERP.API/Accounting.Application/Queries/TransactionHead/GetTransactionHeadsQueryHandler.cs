using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadsQueryHandler(
    ILogger<GetTransactionHeadsQueryHandler> logger,
    GetTransactionHeadsQueryValidator validator,
    ITransactionHeadRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetTransactionHeadsQuery, QueryRecordsResponse<TransactionHeadResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<TransactionHeadResponse>> Handle(
        GetTransactionHeadsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var result = await repository.GetTransactionHeads(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var transactionHeadResponse = mapper.Map<TransactionHeadResponse[]>(
                result.transactionHeads
            );

            return QueryRecordsResponse<TransactionHeadResponse>.BuildSuccessResponse(
                count: result.Count,
                records: transactionHeadResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            return QueryRecordsResponse<TransactionHeadResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    #endregion
    }
}
