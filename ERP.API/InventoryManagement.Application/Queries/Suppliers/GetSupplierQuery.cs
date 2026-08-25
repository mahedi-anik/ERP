using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Suppliers;

public class GetSupplierQuery : IRequest<QueryRecordResponse<SupplierResponse>>
{
    public string Id { get; set; }
}
