using Base.Domain.Entities.Base;
using Base.Domain.Enums;

namespace Base.Domain.Entities.Identity;

public class OrganizationScheduleGenerationRule : OrganizationalEntityBase
{
    public ScheduleTypeEnum ScheduleType { get; set; }

    public int Amount { get; set; }

    public int NumberOfDaysToPay { get; set; }

    public int PenaltyAmount { get; set; }

    public PenaltyRecurrence PenaltyRecurrence { get; set; }
}