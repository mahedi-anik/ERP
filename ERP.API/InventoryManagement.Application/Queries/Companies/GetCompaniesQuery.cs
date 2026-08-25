using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Companies;

public class GetCompaniesQuery : GenericDetailsPaginatedQueryBase<CompanyResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
