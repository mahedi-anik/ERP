using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.FinancialYear;

public class CreateFinancialYearCommand : IRequest<ServiceResponse>
{
    public int? SequenceId { get; set; }
    public string? FinancialYearName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
}
