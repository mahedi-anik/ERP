using Base.Application.Extensions;
using Base.Domain.Entities.Accounting;

namespace Accounting.Application.DTOs.Responses;

public class VoucherItemResponse
{
    public VoucherItemResponse(VoucherItem voucherItem)
    {
        ClassExtensions.MapProperties(source: voucherItem, destination: this);
    }

    public string VoucherId { get; set; } = string.Empty;

    public string? TransactionHeadId { get; set; }

    public string? TransactionHeadName { get; set; }

    public decimal? CRAmount { get; set; }

    public decimal? DRAmount { get; set; }

    public string Note { get; set; } = string.Empty;
}
