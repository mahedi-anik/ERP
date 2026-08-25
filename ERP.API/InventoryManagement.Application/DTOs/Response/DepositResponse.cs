using Base.Application.DTOs.Bases;
using Base.Domain.Enums;

namespace InventoryManagement.Application.DTOs.Response;

public class DepositResponse : EntityBaseResponse
{
    public int SequenceId { get; set; }

    public DateTime DepositDate { get; set; }

    public decimal Amount { get; set; }

    public DepositType DepositType { get; set; }

    public PaymentModeEnum PaymentMode { get; set; }

    public string ReferenceNumber { get; set; }

    public string Remarks { get; set; }

    public string Status { get; set; }

    public List<DepositItemResponse> Items { get; set; }
}
