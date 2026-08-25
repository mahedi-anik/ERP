using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.WorkFlows;

public class AddWorkFlowCommand : IRequest<ServiceResponse>
{
    public string Name { get; set; }

    public int ModuleId { get; set; }

    public int SubmoduleId { get; set; }
}
