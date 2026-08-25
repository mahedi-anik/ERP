using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentsByMemberQuery : QueryRequestBase<AdjustmentResponse>
{
    public string MemberId { get; set; }
}
