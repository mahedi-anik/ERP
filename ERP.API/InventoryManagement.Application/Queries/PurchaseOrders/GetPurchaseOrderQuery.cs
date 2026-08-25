using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrderQuery : IRequest<QueryRecordResponse<PurchaseOrderResponse>>
{
    public string Id { get; set; }
}
