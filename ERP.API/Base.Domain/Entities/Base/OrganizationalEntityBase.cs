using System.ComponentModel.DataAnnotations.Schema;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.Interface;

namespace Base.Domain.Entities.Base;

public class OrganizationalEntityBase : AuditableEntityBase, IOrganizationalEntityBase
{
    public string? OrganizationId { get; set; }

    [ForeignKey(nameof(OrganizationId))]
    public virtual Organization Organization { get; set; }
}
