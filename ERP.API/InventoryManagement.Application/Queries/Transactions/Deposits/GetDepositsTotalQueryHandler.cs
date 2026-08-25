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

public class GetDepositsTotalQueryHandler(
    //ILogger<GetDepositsTotalQueryHandler> logger,
    GetDepositsTotalQueryValidator validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    //IEntitySubscriptionSettingHelper entitySubscriptionSettingHelper,
    IDepositQueryFilterService depositQueryFilterService,
    IMapper mapper
) : IRequestHandler<GetDepositsTotalQuery, QueryRecordResponse<DepositResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<DepositResponse>> Handle(
        GetDepositsTotalQuery query,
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

        //var dbSet = genericRepository
        //    .GetAsQueryable<Deposit>()
        //    .Include(i => i.Items)
        //    .ThenInclude(i => i.Member)
        //    .Include(i => i.Items)
        //    .ThenInclude(i => i.Account)
        //    .Join(
        //        genericRepository.GetAsQueryable<DepositItem>(),
        //        d => d.Id,
        //        di => di.DepositId,
        //        (d, di) =>
        //            new DepositResult()
        //            {
        //                Deposit = d,
        //                OrganizationId = d.OrganizationId,
        //                Member = di.Member,
        //                Account = di.Account,
        //                MemberId = di.MemberId,
        //                AccountId = di.AccountId,
        //                CreatedBy = d.CreatedBy,
        //            }
        //    );

        //var total = await dbSet
        //    .Where(predicate: datafilters)
        //    .Select(x => new { x.Deposit.Id, x.Deposit.Amount })
        //    .Distinct()
        //    .SumAsync(x => x.Amount, cancellationToken: cancellationToken);

        var total = await genericRepository.SumAsync(
            specification: new GetDepositResultsSpecification(
                baseExpression: datafilters,
                authContext: authCtx
            ),
            selector: x => x.Deposit.Amount
        );

        return new QueryRecordResponse<DepositResponse>().BuildSuccessResponse(
            result: new DepositResponse() { Amount = total },
            authCtx.RequestUri
        );
    }

    #endregion
}
