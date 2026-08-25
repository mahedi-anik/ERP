using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.TransactionHead;

public class CreateTransactionHeadCommand : IRequest<ServiceResponse>
{
    public int? SequenceId { get; set; }
    public string? AccountHeadTypeId { get; set; }
    public string? AccountSubHeadTypeId { get; set; }
    public string? TransactionHeadName { get; set; }
    public bool IsActive { get; set; }
}
