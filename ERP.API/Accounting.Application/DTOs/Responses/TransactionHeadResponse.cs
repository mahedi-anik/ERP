namespace Accounting.Application.DTOs.Responses;

public class TransactionHeadResponse
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? AccountHeadTypeId { get; set; }
    public string? AccountHeadTypeName { get; set; }
    public string? AccountSubHeadTypeId { get; set; }
    public string? AccountSubHeadTypeName { get; set; }
    public string? TransactionHeadName { get; set; }
    public bool IsActive { get; set; }
}
