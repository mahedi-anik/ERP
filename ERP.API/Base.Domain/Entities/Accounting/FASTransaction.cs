using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.InventoryManagement;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Accounting;

public class FASTransaction : AuditableEntityBase
{
    public string EntityId { get; set; } = string.Empty;

    public string? PaymentTransactionId { get; set; }

    [ForeignKey(nameof(PaymentTransactionId))]
    public virtual PaymentTransaction? PaymentTransaction { get; set; }

    public TransactionType TransactionType { get; set; }

    public string? TransactionHeadId { get; set; }

    [ForeignKey(nameof(TransactionHeadId))]
    public virtual TransactionHead? TransactionHead { get; set; }

    public DateTime? TransactionDate { get; set; }

    public decimal? CR { get; set; }

    public decimal? DR { get; set; }

    public string? VoucherNo { get; set; }

    public string? Note { get; set; }

    public string? PaymentTypeId { get; set; }

    //public string? ChequeNo { get; set; }
    //public string? ReferenceNo { get; set; }

    public VoucherType? VoucherType { get; set; }

    [NotMapped]
    public AccountHeadTypes? AccountHeadTypes { get; set; }

    [NotMapped]
    public AccountSubHeadTypes? AccountSubHeadTypes { get; set; }
}
