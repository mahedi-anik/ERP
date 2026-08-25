using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Transactions.Adjustments;

public class GetAdjustmentQuery : IRequest<QueryRecordResponse<AdjustmentResponse>>
{
    public string Id { get; set; }
}
