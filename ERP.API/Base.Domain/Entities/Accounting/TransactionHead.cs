using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Accounting;

public class TransactionHead : AuditableEntityBase
{
    public int? SequenceId { get; set; }
    public string? AccountHeadTypeId { get; set; }

    [ForeignKey(nameof(AccountHeadTypeId))]
    public virtual AccountHeadTypes? AccountHeadTypes { get; set; }
    public string? AccountSubHeadTypeId { get; set; }

    [ForeignKey(nameof(AccountSubHeadTypeId))]
    public virtual AccountSubHeadTypes? AccountSubHeadTypes { get; set; }
    public string? TransactionHeadName { get; set; }
}
