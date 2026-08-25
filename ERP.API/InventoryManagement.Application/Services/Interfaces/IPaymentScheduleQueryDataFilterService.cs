using System.Linq.Expressions;
using InventoryManagement.Application.Queries.PaymentSchedules.Bases;

namespace InventoryManagement.Application.Services.Interfaces;

public interface IPaymentScheduleQueryDataFilterService
{
    Task<Expression<Func<PaymentSchedule, bool>>> BuildPaymentScheduleDataFilters(
        GetPaymentSchedulesBaseQuery query,
        Expression<Func<PaymentSchedule, bool>> dataFilters
    );
}
