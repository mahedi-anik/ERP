using Base.Application.Attributes;
using Base.Application.DTOs.Responses;
using Base.Shared.Constants;
using InventoryManagement.Application.Commands.ProductBrands;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Queries.ProductBrands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Presentation.Controllers.InventoryManagement;

[ApiController]
[AuthorizationNotRequired]
[Route("api/[controller]")]
public class ProductBrandController(
    IMediator mediator,
    IHttpContextAccessor httpContextAccessor
) : ControllerBase
{
    #region Methods

    [HttpGet(EndpointRoutes.Action_GetProductBrand)]
    public async Task<QueryRecordResponse<ProductBrandResponse>> GetProductBrand(
        [FromQuery] GetProductBrandQuery query
    )
    {
        return await mediator.Send(query);
    }

    [HttpGet(EndpointRoutes.Action_GetProductBrands)]
    public async Task<QueryRecordsResponse<ProductBrandResponse>> GetProductBrands(
        [FromQuery] GetProductBrandsQuery query
    )
    {
        return await mediator.Send(query);
    }
    [HttpPost(EndpointRoutes.Action_CreateProductBrand)]
    public async Task<ServiceResponse> CreateProductBrand(CreateProductBrandCommand command)
    {
        return await mediator.Send(command);
    }

    [HttpPut(EndpointRoutes.Action_UpdateProductBrand)]
    public async Task<ServiceResponse> UpdateProductBrand(UpdateProductBrandCommand command)
    {
        return await mediator.Send(command);
    }

    #endregion
}
