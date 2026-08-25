using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.CustomerCategories;

public class GetCustomerCategoryQuery : IRequest<QueryRecordResponse<CustomerCategoryResponse>>
{
    public string Id { get; set; }
}
