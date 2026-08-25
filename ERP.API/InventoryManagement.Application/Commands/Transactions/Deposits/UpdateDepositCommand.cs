using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class UpdateDepositCommand : AddDepositCommand, IRequest<ServiceResponse>
{
    public string Id { get; set; }
}
