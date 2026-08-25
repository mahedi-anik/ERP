using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.SalesOrderDetails;

public class CreateSalesOrderDetailCommand : IRequest<ServiceResponse>
{
    public string SalesOrderId { get; set; }
    public string SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public string WareHouseId { get; set; }
    public string? WarehouseName { get; set; }
    public string ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal? UnitVAT { get; set; }
    public decimal TotalVAT { get; set; }
}
