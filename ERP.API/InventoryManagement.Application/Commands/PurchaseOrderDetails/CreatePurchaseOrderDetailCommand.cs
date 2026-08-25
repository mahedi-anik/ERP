using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.PurchaseOrderDetails;

public class CreatePurchaseOrderDetailCommand : IRequest<ServiceResponse>
{
    public string? PurchaseOrderId { get; set; }
    public string ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? TotalPrice { get; set; }
    public decimal? UnitVAT { get; set; }
    public decimal? TotalVAT { get; set; }
}
