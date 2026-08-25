namespace InventoryManagement.Application.DTOs.Requests;

public class DepositItemRequest
{
    public string Id { get; set; }

    public string DepositId { get; set; }

    public string MemberId { get; set; }

    public string AccountId { get; set; }

    public decimal Amount { get; set; }

    public decimal PenaltyAmount { get; set; }
}
