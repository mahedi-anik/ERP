using Base.Domain.Enums;

namespace Identity.Application.DTOs.Responses;

public class ModuleResponse
{
    public string ModuleId { get; set; } = string.Empty;

    public ModuleTypeEnum ModuleType { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public string ParentModuleId { get; set; }

    public bool IsMenuItem { get; set; }

    public string Icon { get; set; }

    public string IconType { get; set; }

    public int Order { get; set; }

    public ModuleResponse[] ChildModules { get; set; }

    public string[] Features { get; set; }
}
