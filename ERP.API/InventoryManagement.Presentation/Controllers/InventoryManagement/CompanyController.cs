using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Companies;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Companies;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class CompanyController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetCompany)]
    public async Task<QueryRecordResponse<CompanyResponse>> GetCompany(
        [FromQuery] GetCompanyQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetCompanies)]
    public async Task<QueryRecordsResponse<CompanyResponse>> GetCompanies(
        [FromQuery] GetCompaniesQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPut(EndpointRoutes.Action_UpdateCompany)]
    public async Task<ServiceResponse> UpdateCompany(UpdateCompanyCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
