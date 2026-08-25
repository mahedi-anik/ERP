using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.Products;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.Products;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class ProductController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetProduct)]
    public async Task<QueryRecordResponse<ProductResponse>> GetProduct(
        [FromQuery] GetProductQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetProducts)]
    public async Task<QueryRecordsResponse<ProductResponse>> GetProducts(
        [FromQuery] GetProductsQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetProductsByCategory)]
    public async Task<QueryRecordsResponse<ProductResponse>> GetProductsByCategory(
        [FromQuery] GetProductsByCategoryQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpPost(EndpointRoutes.Action_CreateProduct)]
    public async Task<ServiceResponse> CreateProduct(CreateProductCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateProduct)]
    public async Task<ServiceResponse> UpdateProduct(UpdateProductCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
