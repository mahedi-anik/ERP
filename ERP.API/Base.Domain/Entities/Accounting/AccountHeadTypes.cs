using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Accounting;

public class AccountHeadTypes : AuditableEntityBase
{
    public int? SequenceId { get; set; }

    public string? AccountHeadTypeName { get; set; }
}
