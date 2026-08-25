using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Accounting;

public class Voucher : AuditableEntityBase
{
    public string VoucherNo { get; set; } = string.Empty;

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public string AccountHeadTypeId { get; set; } = string.Empty;

    [ForeignKey(nameof(AccountHeadTypeId))]
    public AccountHeadTypes AccountHeadType { get; set; }

    public string? AccountSubHeadTypeId { get; set; } = string.Empty;

    [ForeignKey(nameof(AccountSubHeadTypeId))]
    public AccountSubHeadTypes? AccountSubHeadType { get; set; }

    public decimal Amount { get; set; }

    public string PartyName { get; set; } = string.Empty;

    public PaymentMode PaymentMode { get; set; }

    public string PaymentTypeId { get; set; } = string.Empty;

    //public string Account { get; set; } = string.Empty; // Bank Account or Cash

    public string? ChequeNumber { get; set; } // Nullable, used for cheque payments

    public string? TransactionReference { get; set; } // For UPI, Bank Transfers, etc.

    public VoucherType VoucherType { get; set; } // Credit, Debit, Contra, etc.

    public virtual ICollection<VoucherItem> Items { get; set; } = new List<VoucherItem>();
}
