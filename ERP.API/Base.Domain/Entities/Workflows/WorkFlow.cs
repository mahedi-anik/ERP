using System.ComponentModel.DataAnnotations;
using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Workflows;

public class WorkFlow : OrganizationalEntityBase
{
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    public string ModuleId { get; set; }

    public string? SubModuleId { get; set; }

    public virtual List<WorkFlowStep> WorkFlowSteps { get; set; }
}
