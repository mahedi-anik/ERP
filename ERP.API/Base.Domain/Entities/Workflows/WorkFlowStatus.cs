using System.ComponentModel.DataAnnotations;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Workflows;

public class WorkFlowStatus : OrganizationalEntityBase
{
    [StringLength(50)]
    public string Name { get; set; }

    public string ModuleId { get; set; }

    public string? SubModuleId { get; set; }
}
