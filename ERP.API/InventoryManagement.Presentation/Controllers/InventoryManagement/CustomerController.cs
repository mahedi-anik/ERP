using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Customers;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Customers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class CustomerController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetCustomer)]
    public async Task<QueryRecordResponse<CustomerResponse>> GetCustomer(
        [FromQuery] GetCustomerQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetCustomers)]
    public async Task<QueryRecordsResponse<CustomerResponse>> GetCustomers(
        [FromQuery] GetCustomersQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateCustomer)]
    public async Task<ServiceResponse> CreateCustomer(CreateCustomerCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateCustomer)]
    public async Task<ServiceResponse> UpdateCustomer(UpdateCustomerCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
