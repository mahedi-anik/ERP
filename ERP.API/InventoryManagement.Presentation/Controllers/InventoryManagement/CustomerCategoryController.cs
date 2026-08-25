using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.CustomerCategories;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.CustomerCategories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class CustomerCategoryController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetCustomerCategory)]
    public async Task<QueryRecordResponse<CustomerCategoryResponse>> GetCustomerCategory(
        [FromQuery] GetCustomerCategoryQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetCustomerCategories)]
    public async Task<QueryRecordsResponse<CustomerCategoryResponse>> GetCustomerCategories(
        [FromQuery] GetCustomerCategoriesQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateCustomerCategory)]
    public async Task<ServiceResponse> CreateCustomerCategory(CreateCustomerCategoryCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateCustomerCategory)]
    public async Task<ServiceResponse> UpdateCustomerCategory(UpdateCustomerCategoryCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
