using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Customers;

public class GetCustomerQuery : IRequest<QueryRecordResponse<CustomerResponse>>
{
    public string Id { get; set; }
}
