using Base.Application.DTOs.Bases;
using Base.Domain.Enums;

namespace InventoryManagement.Application.DTOs.Response;

public class AdjustmentResponse : EntityBaseResponse
{
    public int SequenceId { get; set; }

    public DateTime AdjustmentDate { get; set; }

    public decimal Amount { get; set; }

    public AdjustmentType AdjustmentType { get; set; }

    public PaymentModeEnum PaymentMode { get; set; }

    public string ReferenceNumber { get; set; }

    public string Remarks { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public List<AdjustmentItemResponse> Items { get; set; }
}
