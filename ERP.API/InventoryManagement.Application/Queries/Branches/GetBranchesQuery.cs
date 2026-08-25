using Base.Application.DTOs.Requests;
using InventoryManagement.Application.DTOs.Response;

namespace InventoryManagement.Application.Queries.Branches;

public class GetBranchesQuery : GenericDetailsPaginatedQueryBase<BranchResponse>
{
    public string SearchTerm { get; set; } = string.Empty;
}
