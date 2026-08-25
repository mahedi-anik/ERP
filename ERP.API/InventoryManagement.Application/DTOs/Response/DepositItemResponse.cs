using Base.Application.DTOs.Bases;

namespace InventoryManagement.Application.DTOs.Response;

public class DepositItemResponse : EntityBaseResponse
{
    public string DepositId { get; set; }

    public string AccountId { get; set; }

    public virtual AccountMinimalResponse Account { get; set; }

    public string MemberId { get; set; }

    public virtual MemberMinimalResponse Member { get; set; }

    public decimal Amount { get; set; }

    public decimal PenaltyAmount { get; set; }

    public List<DepositItemDetailResponse> DepositItemDetails { get; set; }
}
