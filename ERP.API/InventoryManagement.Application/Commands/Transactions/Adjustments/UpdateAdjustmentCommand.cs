using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Transactions.Adjustments;

public class UpdateAdjustmentCommand : AddAdjustmentCommand, IRequest<ServiceResponse>
{
    public string Id { get; set; }
}
