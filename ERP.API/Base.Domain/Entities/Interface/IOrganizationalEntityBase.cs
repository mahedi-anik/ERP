namespace Base.Domain.Entities.Interface;

public interface IOrganizationalEntityBase : IAuditableEntityBase
{
    string OrganizationId { get; set; }
}
