using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using MediatR;

namespace Identity.Application.Commands.AppModules;

public class AddModuleCommand : IRequest<ServiceResponse>
{
    public ModuleTypeEnum ModuleType { get; set; }
    public string MenuText { get; set; } = string.Empty;
    public string NavigationRoute { get; set; } = string.Empty;
    public int? ParentModuleId { get; set; }
    public bool IsMenuItem { get; set; } = true;
    public short Order { get; set; }
    public string? Icon { get; set; }
}
