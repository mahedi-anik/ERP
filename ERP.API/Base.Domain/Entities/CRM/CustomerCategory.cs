using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.CRM;

public class CustomerCategory : AuditableEntityBase
{
    public string CategoryName { get; set; }
    public string? Description { get; set; }
}
