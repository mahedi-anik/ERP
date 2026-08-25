using Base.Application.DTOs.Bases;

namespace InventoryManagement.Application.DTOs.Response;

public class DepositItemDetailResponse : EntityBaseResponse
{
    public string DepositId { get; set; }

    public string DepositItemId { get; set; }

    public decimal Amount { get; set; }

    public decimal PenaltyAmount { get; set; }

    public string PaymentScheduleId { get; set; }

    public PaymentScheduleResponse PaymentSchedule { get; set; }
}
