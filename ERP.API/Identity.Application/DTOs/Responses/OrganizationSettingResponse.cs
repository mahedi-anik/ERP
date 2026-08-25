using Base.Application.DTOs.Responses;
using Base.Domain.Enums;

namespace Identity.Application.DTOs.Responses;

public class OrganizationSettingResponse
{
    public string OrganizationId { get; set; }

    public EntityMinimalResponse Organization { get; set; }

    public ScheduleGenerationMode ScheduleGenerationMode { get; set; }
}
