using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using InventoryManagement.Application.Specifications;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentsTotalQueryHandler(
    ILogger<GetAdjustmentsTotalQueryHandler> logger,
    GetAdjustmentsTotalQueryValidator validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IAdjustmentQueryFilterService adjustmentQueryFilterService,
    IMapper mapper
) : IRequestHandler<GetAdjustmentsTotalQuery, QueryRecordResponse<AdjustmentResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<AdjustmentResponse>> Handle(
        GetAdjustmentsTotalQuery query,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        // Decide whether to include Member or not
        //Func<IQueryable<AdjustmentItem>, IIncludableQueryable<AdjustmentItem, object>> includes =
        //    query => query.Include(i => i.Account).ThenInclude(i => i.Member);

        var datafilters = await adjustmentQueryFilterService.GetAdjustmentsQueryDataFilter(
            new(SearchTerm: query.SearchTerm, FromDate: query.FromDate, ToDate: query.ToDate)
        );

        //var dbSet = genericRepository
        //    .GetAsQueryable(predicate: datafilters)
        //    .Join(
        //        genericRepository.GetAsQueryable<Adjustment>(),
        //        di => di.AdjustmentId,
        //        d => d.Id,
        //        (di, d) => new { Adjustment = d }
        //    );

        //var total = await dbSet.SumAsync(
        //    x => x.Adjustment.Amount,
        //    cancellationToken: cancellationToken
        //);


        var total = await genericRepository.SumAsync(
            specification: new GetAdjustmentResultsSpecification(
                baseExpression: datafilters,
                authContext: authCtx
            ),
            selector: x => x.Adjustment.Amount
        );

        return new QueryRecordResponse<AdjustmentResponse>().BuildSuccessResponse(
            result: new AdjustmentResponse() { Amount = total },
            authCtx.RequestUri
        );
    }

    #endregion
}
