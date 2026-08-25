using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.TransactionHead;

public class GetTransactionHeadTypesByAccountsHeadSubHeadQueryHandler(
    ILogger<GetTransactionHeadTypesByAccountsHeadSubHeadQueryHandler> logger,
    GetTransactionHeadTypesByAccountsHeadSubHeadQueryValidator validator,
    ITransactionHeadRepository transactionHeadRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
)
    : IRequestHandler<
        GetTransactionHeadTypesByAccountsHeadSubHeadQuery,
        QueryRecordsResponse<TransactionHeadResponse>
    >
{
    #region Methods

    public async Task<QueryRecordsResponse<TransactionHeadResponse>> Handle(
        GetTransactionHeadTypesByAccountsHeadSubHeadQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var result = await transactionHeadRepository.GetTransactionHeadsByAccountsHeadSubHead(
                accountHeadTypeId: request.AccountHeadTypeId,
                accountSubHeadTypeId: request.AccountSubHeadTypeId
            );

            var count = result.Count;
            var transactionHeadResponse = mapper.Map<TransactionHeadResponse[]>(
                result.transactionHeads
            );

            return QueryRecordsResponse<TransactionHeadResponse>.BuildSuccessResponse(
                count: count,
                records: transactionHeadResponse,
                requestUri: authCtx.RequestUri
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
    }

    #endregion
}
