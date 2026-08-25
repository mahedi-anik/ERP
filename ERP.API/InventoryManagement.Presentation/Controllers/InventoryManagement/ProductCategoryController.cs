using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.ProductCategories;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.ProductCategories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class ProductCategoryController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetProductCategory)]
    public async Task<QueryRecordResponse<ProductCategoryResponse>> GetProductCategory(
        [FromQuery] GetProductCategoryQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetProductCategories)]
    public async Task<QueryRecordsResponse<ProductCategoryResponse>> GetProductCategories(
        [FromQuery] GetProductCategoriesQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateProductCategory)]
    public async Task<ServiceResponse> CreateProductCategory(CreateProductCategoryCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateProductCategory)]
    public async Task<ServiceResponse> UpdateProductCategory(UpdateProductCategoryCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
