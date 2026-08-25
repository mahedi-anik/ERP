using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationQuery : IRequest<QueryRecordResponse<DesignationResponse>>
{
    public string Id { get; set; }
}
