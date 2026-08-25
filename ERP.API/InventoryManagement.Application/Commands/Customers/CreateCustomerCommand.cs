using Base.Application.DTOs;
using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Customers;

public class CreateCustomerCommand : IRequest<ServiceResponse>
{
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? CustomerCategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CustomerName { get; set; }
    public string? TransactionHeadId { get; set; }
    public string? TransactionHeadName { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public decimal CreditLimit { get; set; }
    public bool IsCreditHold { get; set; }
    public string? PrimaryContactName { get; set; }
    public string? PrimaryContactPhone { get; set; }
    public string? PrimaryContactEmail { get; set; }
    public bool IsActive { get; set; }

}
