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

public class GetAdjustmentsQueryHandler(
    ILogger<GetAdjustmentsQueryHandler> logger,
    GetAdjustmentsQueryValidator validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IAdjustmentQueryFilterService adjustmentQueryFilterService,
    IMapper mapper
) : IRequestHandler<GetAdjustmentsQuery, QueryRecordsResponse<AdjustmentResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<AdjustmentResponse>> Handle(
        GetAdjustmentsQuery query,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var datafilters = await adjustmentQueryFilterService.GetAdjustmentsQueryDataFilter(
            new(SearchTerm: query.SearchTerm, FromDate: query.FromDate, ToDate: query.ToDate)
        );

        //var dbSet = genericRepository
        //    .GetAsQueryable(predicate: datafilters)
        //    .Join(
        //        genericRepository.GetAsQueryable<Adjustment>().Include(i => i.Items),
        //        di => di.AdjustmentId,
        //        d => d.Id,
        //        (di, d) =>
        //            new
        //            {
        //                Adjustment = d,
        //                di.Member,
        //                di.Account,
        //            }
        //    );

        //var (Count, Records) = await genericRepository.FindManyAsync(
        //    dataFilters: null,
        //    pageIndex: query.PageIndex,
        //    pageSize: query.PageSize,
        //    sortField: query.SortField,
        //    sortOrder: query.SortOrder,
        //    //includes: includes
        //    dbset: dbSet
        //);

        var (count, records) = await genericRepository.FindManyAsync(
            specification: new GetAdjustmentResultsSpecification(
                baseExpression: datafilters,
                authContext: authCtx
            ),
            pageIndex: query.PageIndex,
            pageSize: query.PageSize,
            sortField: query.SortField,
            sortOrder: query.SortOrder
        );

        List<AdjustmentResponse> response = [];
        foreach (var record in records)
        {
            response.Add(mapper.Map<AdjustmentResponse>(record.Adjustment));
        }

        return new QueryRecordsResponse<AdjustmentResponse>().BuildSuccessResponse(
            count: count,
            records: [.. response],
            authCtx.RequestUri
        );
    }

    #endregion
}
