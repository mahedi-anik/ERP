using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositQuery : IRequest<QueryRecordResponse<DepositResponse>>
{
    public string Id { get; set; }
}
