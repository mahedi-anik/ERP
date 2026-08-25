using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Accounting;
using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.InventoryManagement;

public class PaymentTransaction : OrganizationalEntityBase
{
    public string ParentId { get; set; }

    public string ItemId { get; set; }

    public string? TransactionHeadId { get; set; }

    [ForeignKey(nameof(TransactionHeadId))]
    public TransactionHead TransactionHead { get; set; }

    //public string AccountId { get; set; }

    //[ForeignKey(nameof(AccountId))]
    //public virtual Account Account { get; set; }

    //public string? PaymentScheduleId { get; set; }

    //[ForeignKey(nameof(PaymentScheduleId))]
    //public PaymentSchedule? PaymentSchedule { get; set; }

    public decimal Amount { get; set; }

    public int SequenceNumber { get; set; }

    public TransactionType TransactionType { get; set; }

    public TranSide TranSide { get; set; }

    public AdjustmentType? AdjustmentType { get; set; }
}
