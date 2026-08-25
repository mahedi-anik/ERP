namespace Accounting.Application.DTOs.Responses;

public class FinancialYearResponse
{
    public string Id { get; set; }
    public int? SequenceId { get; set; }
    public string? FinancialYearName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
}
