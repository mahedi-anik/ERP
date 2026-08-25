namespace InventoryManagement.Application.Services.Interfaces
{
    public interface IPaymentScheduleGeneratorService
    {
        Task<PaymentSchedule[]> GeneratePaymentSchedules(
            string[] accountIds,
            DateTime? uptoPaymentMonth = null
        );
    }
}
