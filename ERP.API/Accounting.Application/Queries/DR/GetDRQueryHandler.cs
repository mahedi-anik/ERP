using Accounting.Application.DTOs.Requests;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.DR;

public class GetDRQueryHandler(
    ILogger<GetDRQueryHandler> logger,
    GetDRQueryValidator validator,
    IDRRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetDRQuery, QueryRecordsResponse<TransactionRequest>>
{
    #region Methods

    public async Task<QueryRecordsResponse<TransactionRequest>> Handle(
        GetDRQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetDRTransactionsByVoucherNo(
                voucherType: VoucherType.DR,
                VoucherNo: request.VoucherNo
            );

            var drResponse = mapper.Map<TransactionRequest[]>(result.transactions);

            return QueryRecordsResponse<TransactionRequest>.BuildSuccessResponse(
                count: result.Count,
                records: drResponse,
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
    #endregion
}
