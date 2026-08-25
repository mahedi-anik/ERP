using Base.Application.DTOs;
using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using InventoryManagement.Application.DTOs.Requests;
using MediatR;

namespace InventoryManagement.Application.Commands.Transactions.Deposits;

public class AddDepositCommand : WorkFlowTranBaseCommand, IRequest<ServiceResponse>
{
    public DateTime DepositDate { get; set; }

    public PaymentModeEnum PaymentMode { get; set; }

    public decimal Amount { get; set; }

    public DepositType DepositType { get; set; }

    public string ReferenceNumber { get; set; }

    public string Remarks { get; set; }

    public int SequenceId { get; set; }

    public DepositItemRequest[] Items { get; set; }

    public override bool EvaluateExpression(string expression)
    {
        return true;
    }
}
