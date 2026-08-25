namespace Accounting.Application.DTOs.Responses;

public class AccountHeadTypesResponse
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? AccountHeadTypeName { get; set; }
    public bool IsActive { get; set; }
}
