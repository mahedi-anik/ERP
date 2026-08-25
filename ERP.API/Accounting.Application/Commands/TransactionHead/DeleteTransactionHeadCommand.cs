using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.TransactionHead;

public class DeleteTransactionHeadCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}
