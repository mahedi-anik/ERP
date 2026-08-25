using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.HRM;

public class Department : AuditableEntityBase
{
    public string? DepartmentName { get; set; }
    public string? Remarks { get; set; }
}
