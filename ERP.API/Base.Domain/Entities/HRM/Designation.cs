using Base.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.HRM;

public class Designation : AuditableEntityBase
{
    public string? DepartmentId { get; set; }
    [ForeignKey(nameof(DepartmentId))]
    public virtual Department? Department { get; set; }
    public string? DesignationName { get; set; }
    public string? Remarks { get; set; }
}
