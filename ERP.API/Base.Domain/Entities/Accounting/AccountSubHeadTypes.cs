using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Accounting;

public class AccountSubHeadTypes : AuditableEntityBase
{
    public string AccountHeadTypeId { get; set; }

    [ForeignKey(nameof(AccountHeadTypeId))]
    public virtual AccountHeadTypes? AccountHeadTypes { get; set; }

    public string? AccountSubHeadTypeName { get; set; }
}
