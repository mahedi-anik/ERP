using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.ProductCategories;

public class CreateProductCategoryCommand : IRequest<ServiceResponse>
{
    public int? SequenceId { get; set; }
    public string? CategoryName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
