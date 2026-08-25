using Base.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Commands.WorkFlows;

public class DeleteWorkFlowCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
}
