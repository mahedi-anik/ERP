using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Accounting;

public class FinancialYear : AuditableEntityBase
{
    public int SequenceId { get; set; }
    public string? FinancialYearName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
