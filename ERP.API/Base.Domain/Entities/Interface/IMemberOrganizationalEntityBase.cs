namespace Base.Domain.Entities.Interface;

public interface IMemberOrganizationalEntityBase : IOrganizationalEntityBase
{
    string MemberId { get; set; }
}
