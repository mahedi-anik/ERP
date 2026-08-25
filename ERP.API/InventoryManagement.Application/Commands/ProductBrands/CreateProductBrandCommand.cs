using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.ProductBrands;

public class CreateProductBrandCommand : IRequest<ServiceResponse>
{
    public int? SequenceId { get; set; }
    public string? BrandName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
