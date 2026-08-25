using Base.Application.DTOs;
using Base.Application.DTOs.Responses;
using Base.Domain.Enums;
using InventoryManagement.Application.DTOs.Requests;
using MediatR;

namespace InventoryManagement.Application.Commands.Transactions.Adjustments;

public class AddAdjustmentCommand : WorkFlowTranBaseCommand, IRequest<ServiceResponse>
{
    public DateTime AdjustmentDate { get; set; }

    public PaymentModeEnum PaymentMode { get; set; }

    public decimal Amount { get; set; }

    public AdjustmentType AdjustmentType { get; set; }

    public string ReferenceNumber { get; set; }

    public string Remarks { get; set; }

    public int SequenceId { get; set; }

    public AdjustmentItemRequest[] Items { get; set; }

    public override bool EvaluateExpression(string expression)
    {
        return true;
    }
}
