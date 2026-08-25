using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Accounting;

public class VoucherItem : EntityBase
{
    public string VoucherId { get; set; } = string.Empty;

    [ForeignKey(nameof(VoucherId))]
    public Voucher? Voucher { get; set; } // Navigation property

    public string? TransactionHeadId { get; set; }

    public decimal CRAmount { get; set; }

    public decimal DRAmount { get; set; }

    public string Note { get; set; } = string.Empty;
}
