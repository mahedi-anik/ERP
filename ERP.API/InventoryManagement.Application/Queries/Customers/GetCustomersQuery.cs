using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Customers;

public class GetCustomersQuery : GenericDetailsPaginatedQueryBase<CustomerResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
