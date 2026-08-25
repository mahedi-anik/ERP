using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Branches;

public class GetBranchQuery : IRequest<QueryRecordResponse<BranchResponse>>
{
    public string Id { get; set; }
}
