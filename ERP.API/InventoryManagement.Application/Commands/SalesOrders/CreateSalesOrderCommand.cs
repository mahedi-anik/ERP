using Base.Application.DTOs.Responses;
using InventoryManagement.Application.Commands.SalesOrderDetails;
using MediatR;

namespace InventoryManagement.Application.Commands.SalesOrders;

public class CreateSalesOrderCommand : IRequest<ServiceResponse>
{
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? InvoiceNo { get; set; }
    public string CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal TotalDiscount { get; set; }
    public string? TransactionVoucherId { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime? LastPaymentDate { get; set; }
    public List<CreateSalesOrderDetailCommand>? SalesOrderDetails { get; set; }

}
