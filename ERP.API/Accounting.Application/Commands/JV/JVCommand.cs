using Accounting.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.JV;

public class JVCommand : IRequest<ServiceResponse>
{
    public List<TransactionRequest> TransactionResponses { get; set; } = [];
}
