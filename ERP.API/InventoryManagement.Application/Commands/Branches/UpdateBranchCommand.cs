using Base.Application.DTOs.Responses;
using MediatR;

namespace InventoryManagement.Application.Commands.Branches;

public class UpdateBranchCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public string? BranchName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? OptionalPhoneNumber { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}
