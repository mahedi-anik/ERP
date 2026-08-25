namespace Accounting.Application.DTOs.Responses;

public class AccountSubHeadTypesResponse
{
    public string Id { get; set; }
    public string? AccountHeadTypeId { get; set; }
    public string? AccountHeadTypeName { get; set; }
    public string? AccountSubHeadTypeName { get; set; }
    public bool IsActive { get; set; }
}
