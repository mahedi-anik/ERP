using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Departments;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Departments;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class DepartmentController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetDepartment)]
    public async Task<QueryRecordResponse<DepartmentResponse>> GetDepartment(
        [FromQuery] GetDepartmentQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetDepartments)]
    public async Task<QueryRecordsResponse<DepartmentResponse>> GetDepartments(
        [FromQuery] GetDepartmentsQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateDepartment)]
    public async Task<ServiceResponse> CreateDepartment(CreateDepartmentCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateDepartment)]
    public async Task<ServiceResponse> UpdateDepartment(UpdateDepartmentCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
