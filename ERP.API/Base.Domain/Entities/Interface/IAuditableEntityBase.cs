namespace Base.Domain.Entities.Interface;

public interface IAuditableEntityBase : IEntityBase
{
    string CreatedBy { get; set; }

    DateTime CreatedDate { get; set; }

    string? ModifiedBy { get; set; }

    DateTime? ModifiedDate { get; set; }

    bool IsActive { get; set; }
}
