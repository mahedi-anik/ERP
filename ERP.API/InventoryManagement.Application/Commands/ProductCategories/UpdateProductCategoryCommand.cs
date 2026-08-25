using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.ProductCategories;

public class UpdateProductCategoryCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? CategoryName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
