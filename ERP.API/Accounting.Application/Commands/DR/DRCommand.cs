using Accounting.Application.DTOs.Requests;
using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.DR;

public class DRCommand : IRequest<ServiceResponse>
{
    public List<TransactionRequest> TransactionResponses { get; set; } = [];
}
