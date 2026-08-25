using Accounting.Application.DTOs.Responses;
using Accounting.Application.Repositories.Interfaces;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Queries.CR;

public class GetCRsQueryHandler(
    ILogger<GetCRsQueryHandler> logger,
    GetCRsQueryValidator validator,
    ICRRepository repository,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetCRsQuery, QueryRecordsResponse<VoucherResponse>>
{
    public async Task<QueryRecordsResponse<VoucherResponse>> Handle(
        GetCRsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetCRTransactions(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize,
                sortField: request.SortField,
                sortOrder: request.SortOrder
            );

            var transactionsResponse = ClassExtensions.MapList<VoucherResponse>(
                sourceList: result.transactions,
                excludedProperties: [nameof(VoucherResponse.Items)]
            );

            return QueryRecordsResponse<VoucherResponse>.BuildSuccessResponse(
                count: result.Count,
                records: [.. transactionsResponse],
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            return QueryRecordsResponse<VoucherResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
