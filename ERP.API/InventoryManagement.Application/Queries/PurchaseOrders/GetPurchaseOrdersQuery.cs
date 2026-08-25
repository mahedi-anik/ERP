using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.PurchaseOrders;

public class GetPurchaseOrdersQuery : GenericDetailsPaginatedQueryBase<PurchaseOrderResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
