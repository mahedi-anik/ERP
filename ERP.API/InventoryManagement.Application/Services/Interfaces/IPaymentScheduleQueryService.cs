using Base.Domain.Entities.Identity;
using InventoryManagement.Application.Queries.PaymentSchedules.Bases;

namespace InventoryManagement.Application.Services.Interfaces;

public interface IPaymentScheduleQueryService
{
    Task<(int count, List<PaymentSchedule> paymentSchedules)> GetDuePaymentSchedules(
        GetPaymentSchedulesBaseQuery query
    );

    Task<(int count, List<PaymentSchedule> paymentSchedules)> GetPaymentSchedules(
        GetPaymentSchedulesBaseQuery query
    );

    Task<bool> GenerateScheduleIfNotExists(Organization organization, string[] accountIds);
}
