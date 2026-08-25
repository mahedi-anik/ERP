using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrdersByBranchQuery
    : QueryRequestBase<PurchaseOrderResponse>
{
    public string BranchId { get; set; }

}
