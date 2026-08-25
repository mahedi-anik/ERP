namespace Base.Application.DTOs.Bases;

public class AuditableEntityResponse : EntityBaseResponse
{
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime? ModifiedOn { get; set; } = null;

    public string ModifiedBy { get; set; } = string.Empty;
}
