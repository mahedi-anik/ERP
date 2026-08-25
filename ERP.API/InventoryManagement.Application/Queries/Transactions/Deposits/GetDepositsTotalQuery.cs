using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsTotalQuery : IRequest<QueryRecordResponse<DepositResponse>>
{
    public string? SearchTerm { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
