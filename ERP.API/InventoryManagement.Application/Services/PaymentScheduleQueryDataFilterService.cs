using System.Linq.Expressions;
using Base.Application.Extensions;
using Base.Application.Utilities;
using Base.Domain.Enums;
using Base.Shared.Constants;
using InventoryManagement.Application.Queries.PaymentSchedules.Bases;
using InventoryManagement.Application.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services;

public class PaymentScheduleQueryDataFilterService(
//IOrganizationalContextDataFilterService organizationalContextDataFilterHelper
) : IPaymentScheduleQueryDataFilterService
{
    #region Methods

    #region Public

    public async Task<Expression<Func<PaymentSchedule, bool>>> BuildPaymentScheduleDataFilters(
        GetPaymentSchedulesBaseQuery query,
        Expression<Func<PaymentSchedule, bool>> dataFilters
    )
    {
        //dataFilters =
        //    await organizationalContextDataFilterHelper.AddMemberOrganizationalContextDataFilter(
        //        dataFilters
        //    );

        dataFilters = ApplySearchTermFromDateToDateFilter(query: query, dataFilters: dataFilters);

        dataFilters = ApplyMemberAccountFilter(query: query, dataFilters: dataFilters);

        dataFilters = ApplyScheduleStatusFilter(query: query, dataFilters: dataFilters);

        return dataFilters;
    }

    #endregion

    #region Private

    private static Expression<Func<PaymentSchedule, bool>> ApplySearchTermFromDateToDateFilter(
        GetPaymentSchedulesBaseQuery query,
        Expression<Func<PaymentSchedule, bool>> dataFilters
    )
    {
        if (!query.SearchTerm.IsNullOrBlank())
        {
            dataFilters = f =>
                f.Member.Code.Contains(query.SearchTerm)
                || f.Member.Name.Contains(query.SearchTerm)
                || f.Account.AccountNumber.Contains(query.SearchTerm);
        }
        if (query.FromDate.HasValue)
        {
            dataFilters = dataFilters.And(f => f.PaymentMonth >= query.FromDate.Value.Date);
        }

        if (query.ToDate.HasValue)
        {
            dataFilters = dataFilters.And(f => f.PaymentMonth <= query.ToDate.Value.Date);
        }

        return dataFilters;
    }

    private static Expression<Func<PaymentSchedule, bool>> ApplyMemberAccountFilter(
        GetPaymentSchedulesBaseQuery query,
        Expression<Func<PaymentSchedule, bool>> dataFilters
    )
    {
        if (
            query.AccountIds is not null
            && query.AccountIds.Length > 0
            && !query.AccountIds.Contains(CommonConstants.QueryParam_All)
        )
        {
            dataFilters = dataFilters.And(x => query.AccountIds.Contains(x.AccountId));
        }

        if (
            query.MemberIds is not null
            && query.MemberIds.Length > 0
            && !query.MemberIds.Contains(CommonConstants.QueryParam_All)
        )
        {
            dataFilters = dataFilters.And(x => query.MemberIds.Contains(x.MemberId));
        }

        return dataFilters;
    }

    private static Expression<Func<PaymentSchedule, bool>> ApplyScheduleStatusFilter(
        GetPaymentSchedulesBaseQuery query,
        Expression<Func<PaymentSchedule, bool>> dataFilters
    )
    {
        switch (query.PaymentStatus)
        {
            case PaymentFilterStatus.DueOnly:
                {
                    dataFilters = dataFilters.And(x =>
                        x.PaymentScheduleStatus != PaymentScheduleStatus.Paid
                    );
                }
                break;
            case PaymentFilterStatus.DueIncludingCurrentMonth:
                {
                    var currentMonth = DateTime.UtcNow.GetBeginningOfMonth().Date;

                    dataFilters = dataFilters.And(x =>
                        x.PaymentScheduleStatus != PaymentScheduleStatus.Paid
                        || x.PaymentMonth.Date == currentMonth
                    );
                }
                break;
            case PaymentFilterStatus.Paid:
                {
                    dataFilters = dataFilters.And(x =>
                        x.PaymentScheduleStatus == PaymentScheduleStatus.Paid
                    );
                }
                break;

            default:
                //No additional filter
                break;
        }

        return dataFilters;
    }

    #endregion

    #endregion
}
