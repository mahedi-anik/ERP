using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class DeleteDepositCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}
