using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Employees;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Employees;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class EmployeeController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetEmployee)]
    public async Task<QueryRecordResponse<EmployeeResponse>> GetEmployee(
        [FromQuery] GetEmployeeQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetEmployees)]
    public async Task<QueryRecordsResponse<EmployeeResponse>> GetEmployees(
        [FromQuery] GetEmployeesQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateEmployee)]
    public async Task<ServiceResponse> CreateEmployee(CreateEmployeeCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateEmployee)]
    public async Task<ServiceResponse> UpdateEmployee(UpdateEmployeeCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
