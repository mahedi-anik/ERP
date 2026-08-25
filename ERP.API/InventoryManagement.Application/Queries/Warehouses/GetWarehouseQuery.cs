using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Warehouses;

public class GetWarehouseQuery : IRequest<QueryRecordResponse<WarehouseResponse>>
{
    public string Id { get; set; }
}
