using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using MediatR;

namespace Identity.Application.Commands.OrganizationSettings;

/// <summary>
/// Set organization setting.
/// </summary>
public class SetOrganizationSettingCommand : IRequest<ServiceResponse>
{
    public string OrganizationId { get; set; }

    public ScheduleGenerationMode ScheduleGenerationMode { get; set; }
}