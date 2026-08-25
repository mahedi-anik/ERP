using Base.Application.DTOs;
using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Companies;

public class UpdateCompanyCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public string? CompanyName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? OptionalPhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    //public string? LogoPath { get; set; }
    public string? TaxId { get; set; }
    public bool IsActive { get; set; }
    public FileUploadRequest ImageURL { get; set; }
    public List<FileUploadRequest> UploadedFiles { get; set; }
}
