namespace InventoryManagement.Application.DTOs.Requests;

public class AdjustmentItemRequest
{
    public string Id { get; set; }

    public string AdjustmentId { get; set; }

    public string MemberId { get; set; }

    public string AccountId { get; set; }

    public decimal Amount { get; set; }

    public decimal PenaltyAmount { get; set; }
}
