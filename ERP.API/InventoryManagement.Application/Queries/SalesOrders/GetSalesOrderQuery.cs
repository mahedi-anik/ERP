using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.SalesOrders;

public class GetSalesOrderQuery : IRequest<QueryRecordResponse<SalesOrderResponse>>
{
    public string Id { get; set; }
}
