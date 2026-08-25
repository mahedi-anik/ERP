using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using MediatR;

namespace Identity.Application.Commands.OrganizationScheduleGenerationRules;

/// <summary>
/// Adds a new organization schedle generation rule .
/// </summary>
public class AddOrganizationScheduleGenerationRuleCommand : IRequest<ServiceResponse>
{
    public string OrganizationId { get; set; }

    public ScheduleTypeEnum ScheduleType { get; set; }

    public int Amount { get; set; }

    public int NumberOfDaysToPay { get; set; }

    public int PenaltyAmount { get; set; }

    public PenaltyRecurrence PenaltyRecurrence { get; set; }
}