using Base.Application.DTOs.Responses;
using MediatR;

namespace Accounting.Application.Commands.FinancialYear;

public class DeleteFinancialYearCommand : IRequest<ServiceResponse>
{
    public string Id { get; set; } = string.Empty;
}
