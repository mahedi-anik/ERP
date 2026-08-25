using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.CustomerCategories;

public class CreateCustomerCategoryCommand : IRequest<ServiceResponse>
{
    public string? CategoryName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
