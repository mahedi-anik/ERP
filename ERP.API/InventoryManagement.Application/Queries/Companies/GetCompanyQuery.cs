using Base.Application.DTOs.Responses;
using InventoryManagement.Application.DTOs.Response;
using MediatR;

namespace InventoryManagement.Application.Queries.Companies;

public class GetCompanyQuery : IRequest<QueryRecordResponse<CompanyResponse>>
{
    public string Id { get; set; }
}
