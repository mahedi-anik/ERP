using Base.Application.DTOs.Bases;

namespace InventoryManagement.Application.DTOs.Response;

public class AdjustmentItemResponse : EntityBaseResponse
{
    public string AdjustmentId { get; set; }

    public string AccountId { get; set; }

    public virtual AccountMinimalResponse Account { get; set; }

    public string MemberId { get; set; }

    public virtual MemberMinimalResponse Member { get; set; }

    public decimal Amount { get; set; }

    public decimal PenaltyAmount { get; set; }

    public List<AdjustmentItemDetailResponse> AdjustmentItemDetails { get; set; }
}

public class AdjustmentItemDetailResponse : EntityBaseResponse
{
    public string AdjustmentId { get; set; }

    public string AdjustmentItemId { get; set; }

    public decimal Amount { get; set; }

    //public decimal PenaltyAmount { get; set; }

    //public string PaymentScheduleId { get; set; }

    //public PaymentScheduleResponse PaymentSchedule { get; set; }
}
