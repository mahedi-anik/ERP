using Base.Application.DTOs;
using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Products;

public class CreateProductCommand : IRequest<ServiceResponse>
{
    public string? BranchId { get; set; }
    public string? BranchName { get; set; }
    public string? ProductCategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? ProductName { get; set; }
    public string? ProductBrandId { get; set; }
    public string? BrandName { get; set; }
    public string? UnitMeasurementId { get; set; }
    public string? MeasurementName { get; set; }
    public string? TransactionHeadId { get; set; }
    public virtual string? TransactionHeadName { get; set; }
    public string? ShortName { get; set; }
    public string? Code { get; set; }
    //public string? ImageURL { get; set; }
    public decimal BuyingPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal VAT { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public FileUploadRequest ImageURL { get; set; }
    public List<FileUploadRequest> UploadedFiles { get; set; }

}
