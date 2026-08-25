using System.Linq.Expressions;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Entities.System;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Base.Application.Queries;

public class GetDashboardQueryHandler(
    ILogger<GetDashboardQueryHandler> logger,
    GetDashboardQueryValidator validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider authenticationContextProvider,
    IOrganizationalContextDataFilterService _organizationalContextDataFilter,
    IMapper mapper
) : IRequestHandler<GetDashboardQuery, QueryRecordResponse<DashboardResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<DashboardResponse>> Handle(
        GetDashboardQuery query,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var filters = await MapDataFilters(request: query);

        // Decide whether to include Member or not
        Func<IQueryable<Dashboard>, IIncludableQueryable<Dashboard, object>> includes = query =>
            query.Include(r => r.DashBoardDetails);

        var result = await genericRepository.FindAsync(dataFilters: filters, includes: includes);

        if (
            result is not null
            && (
                query.InvalidateCache == true
                || result.CreatedDate.GetBeginningOfMonth() != DateTime.UtcNow.GetBeginningOfMonth() // New month, so we need to refresh the dashboard
            )
        )
        {
            // If the dashboard exists and we want to invalidate the cache, we will delete it
            genericRepository.RemoveRange(entities: [.. result.DashBoardDetails]);

            await genericRepository.DeleteByIdAsync<Dashboard>(id: result.Id);

            result = null;
        }

        if (result is null)
        {
            var organizationId = authCtx.GetOrganizationId();

            result = new Dashboard
            {
                OrganizationId = organizationId,
                YearMonth = DateTime.UtcNow.GetYearMonth(),
            };

            await PrepareDashboardDetails(result: result, organizationId: organizationId);

            // Save the new dashboard
            await genericRepository.InsertAsync(result);
        }

        var response = mapper.Map<DashboardResponse>(result);

        return QueryRecordResponse<DashboardResponse>.BuildSuccessResponse(
            result: response,
            requestUri: authCtx.RequestUri
        );
    }

    private async Task<Expression<Func<Dashboard, bool>>> MapDataFilters(GetDashboardQuery request)
    {
        Expression<Func<Dashboard, bool>>? dataFilters = null;

        dataFilters = await _organizationalContextDataFilter.AddOrganizationalContextDataFilter(
            dataFilters: dataFilters
        );

        return dataFilters;
    }

    private async Task PrepareDashboardDetails(Dashboard result, string organizationId)
    {
        //// get total number of Members
        //var memberCount = await genericRepository.CountAsync<Member>(m =>
        //    m.OrganizationId == organizationId
        //);

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_MEMBERS",
        //        Field = "Total Members",
        //        Value = memberCount.ToString("#,##0.##"),
        //    }
        //);

        //// get total number of Accounts
        //var accountCount = await genericRepository.CountAsync<Account>(m =>
        //    m.OrganizationId == organizationId
        //);

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_ACCOUNTS",
        //        Field = "Total Accounts",
        //        Value = accountCount.ToString("#,##0.##"),
        //    }
        //);

        //// Decide whether to include Member or not
        //Func<
        //    IQueryable<PaymentTransaction>,
        //    IIncludableQueryable<PaymentTransaction, object>
        //> includes = query => query.Include(r => r.PaymentSchedule);

        //var (_, paymentTransactions) = await genericRepository.FindAllAsync<PaymentTransaction>(
        //    dataFilters: pt =>
        //        pt.OrganizationId == organizationId
        //        && (
        //            pt.TransactionType == TransactionType.Deposit
        //            || pt.TransactionType == TransactionType.Adjustment
        //        ),
        //    includes: includes
        //);

        //// get total deposited.
        //var totalDeposited = paymentTransactions.Sum(pt => pt.Amount);

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_DEPOSIT",
        //        Field = "Total Deposit",
        //        Value = totalDeposited.ToString("#,##0.##"),
        //    }
        //);

        //await PrepareMonthlyInformation(
        //    result: result,
        //    organizationId: organizationId,
        //    paymentTransactions: paymentTransactions
        //);
    }

    private async Task PrepareMonthlyInformation(
        Dashboard result,
        string organizationId,
        List<PaymentTransaction> paymentTransactions
    )
    {
        //var monthlyPaymentTransactions = paymentTransactions.Where(pt =>
        //    pt.PaymentSchedule != null
        //    && pt.PaymentSchedule!.PaymentMonth.Date == DateTime.UtcNow.GetBeginningOfMonth().Date
        //);

        //// get number of Members paid this month
        //var memberCount = monthlyPaymentTransactions.DistinctBy(x => x.MemberId).Count();

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_MEMBERS_MONTHLY",
        //        Field = "Total Members",
        //        Value = memberCount.ToString("#,##0.##"),
        //    }
        //);

        //// get total number of Accounts
        //var accountCount = monthlyPaymentTransactions.DistinctBy(x => x.AccountId).Count();

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_ACCOUNTS_MONTHLY",
        //        Field = "Total Accounts",
        //        Value = accountCount.ToString("#,##0.##"),
        //    }
        //);

        //// get total deposited.
        //var totalDeposited = monthlyPaymentTransactions.Sum(x => x.Amount);

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_DEPOSIT_MONTHLY",
        //        Field = "Total Deposit",
        //        Value = totalDeposited.ToString("#,##0.##"),
        //    }
        //);

        //await PrepareDueInformation(result: result, organizationId: organizationId);
    }

    private async Task PrepareDueInformation(Dashboard result, string organizationId)
    {
        //// get total due.
        //var paymentSchedules = await genericRepository
        //    .GetAsQueryable<PaymentSchedule>(ps =>
        //        ps.OrganizationId == organizationId
        //        && ps.PaymentScheduleStatus != PaymentScheduleStatus.Paid
        //    )
        //    .ToListAsync();

        //// get total due.
        //var totalDue = paymentSchedules.Sum(x => x.TotalRemainingAmount);

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_DUE",
        //        Field = "Total Due",
        //        Value = totalDue.ToString("#,##0.##"),
        //    }
        //);

        //// get total number of Members
        //var memberCount = paymentSchedules.DistinctBy(m => m.MemberId).Count();

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_MEMBERS_DUE",
        //        Field = "Total Due Members",
        //        Value = memberCount.ToString("#,##0.##"),
        //    }
        //);

        //// get total number of Accounts
        //var accountCount = paymentSchedules.DistinctBy(m => m.AccountId).Count();

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_ACCOUNTS_DUE",
        //        Field = "Total Due Accounts",
        //        Value = accountCount.ToString("#,##0.##"),
        //    }
        //);

        //var monthlyPaymentSchedules = paymentSchedules.Where(x =>
        //    x.PaymentMonth.Date == DateTime.UtcNow.GetBeginningOfMonth()
        //);

        //// get total number of Members
        //var memberCountMonthly = monthlyPaymentSchedules.DistinctBy(m => m.MemberId).Count();

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_MEMBERS_DUE_MONTHLY",
        //        Field = "Total Due Members Monthly",
        //        Value = memberCountMonthly.ToString("#,##0.##"),
        //    }
        //);

        //// get total number of Accounts
        //var accountCountMonthly = monthlyPaymentSchedules.DistinctBy(m => m.AccountId).Count();

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_ACCOUNTS_DUE_MONTHLY",
        //        Field = "Total Due Accounts Monthly",
        //        Value = accountCountMonthly.ToString("#,##0.##"),
        //    }
        //);

        //// get total due monthly.
        //var totalDueMonthly = monthlyPaymentSchedules.Sum(x => x.TotalRemainingAmount);

        //result.DashBoardDetails.Add(
        //    new DashboardDetail
        //    {
        //        Name = "TOTAL_DUE_MONTHLY",
        //        Field = "Total Due Monthly",
        //        Value = totalDueMonthly.ToString("#,##0.##"),
        //    }
        //);
    }

    #endregion
}
