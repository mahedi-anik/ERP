using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Transactions.Deposits;

public class GetDepositsByMemberQuery : QueryRequestBase<DepositResponse>
{
    public string MemberId { get; set; }
}
