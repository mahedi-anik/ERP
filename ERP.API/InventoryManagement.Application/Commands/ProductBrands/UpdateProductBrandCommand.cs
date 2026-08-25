using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.ProductBrands;

public class UpdateProductBrandCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? BrandName { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
