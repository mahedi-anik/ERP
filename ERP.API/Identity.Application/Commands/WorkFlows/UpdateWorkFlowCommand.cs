using Base.Application.DTOs.Responses;
using Base.Application.Validators.Interface;
using MediatR;

namespace Identity.Application.Commands.WorkFlows;

public class UpdateWorkFlowCommand : IRequest<ServiceResponse>, IHasValidOrganizationContext
{
    public string Id { get; set; }

    public string OrganizationId { get; set; }

    public string[] Features { get; set; } = Array.Empty<string>();
}
