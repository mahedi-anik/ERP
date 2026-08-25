using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using InventoryManagement.Application.Specifications;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.Interfaces;
using MediatR;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsQueryHandler(
    //ILogger<GetDepositsQueryHandler> logger,
    GetDepositsQueryValidator validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    //IEntitySubscriptionSettingHelper entitySubscriptionSettingHelper,
    IDepositQueryFilterService depositQueryFilterService,
    IMapper mapper
) : IRequestHandler<GetDepositsQuery, QueryRecordsResponse<DepositResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<DepositResponse>> Handle(
        GetDepositsQuery query,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        // Decide whether to include Member or not
        //Func<IQueryable<Deposit>, IIncludableQueryable<Deposit, object>> includes = query =>
        //    query.Include(i => i.Account).Include(i => i.Member);

        var datafilters = await depositQueryFilterService.GetDepositsQueryDataFilter(
            new(SearchTerm: query.SearchTerm, FromDate: query.FromDate, ToDate: query.ToDate)
        );

        var (count, records) = await genericRepository.FindManyAsync(
            specification: new GetDepositResultsSpecification(
                baseExpression: datafilters,
                authContext: authCtx
            ),
            pageIndex: query.PageIndex,
            pageSize: query.PageSize,
            sortField: query.SortField,
            sortOrder: query.SortOrder
        );

        List<DepositResponse> response = [];
        foreach (var record in records.DistinctBy(x => x.Deposit.Id))
        {
            response.Add(mapper.Map<DepositResponse>(record.Deposit));
        }

        return new QueryRecordsResponse<DepositResponse>().BuildSuccessResponse(
            count: count,
            records: [.. response],
            authCtx.RequestUri
        );
    }

    #endregion
}
