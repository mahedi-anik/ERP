using Base.Application.DTOs.Bases;
using Base.Domain.Enums;

namespace Identity.Application.DTOs.Responses;

public class ScheduleGenerationRuleResponse : OrganizationalEntityResponse
{
    public ScheduleTypeEnum ScheduleType { get; set; }

    public int Amount { get; set; }

    public int NumberOfDaysToPay { get; set; }

    public int PenaltyAmount { get; set; }

    public PenaltyRecurrence PenaltyRecurrence { get; set; }
}
