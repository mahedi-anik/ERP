using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrdersByBranchQuery
    : QueryRequestBase<SalesOrderResponse>
{
    public string BranchId { get; set; }

}
