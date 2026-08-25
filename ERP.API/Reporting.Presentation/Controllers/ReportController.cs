using Base.Application.Extensions;
using Base.Shared.Constants;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Queries;
using Reporting.Application.Queries.AvailableStockQueries;
using Reporting.Application.Queries.PurchaseQueries;
using Reporting.Application.Queries.SalesQueries;

namespace Reporting.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    #region Methods

    [HttpGet(EndpointRoutes.Action_GetReport)]
    public async Task<IActionResult> GetReport([FromQuery] ReportQuery query)
    {
        var fileResponse = await mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null) // && blobFileResponse.Result.ContentType is not null)
        {
            return File(fileResponse.Result.Bytes, fileResponse.Result.ReportName.GetContentType(), fileResponse.Result.ReportName);
        }
        return BadRequest();
    }
    #region Inventoty Reports

    #region Purchase Reports

    [HttpGet(EndpointRoutes.Action_GetPurchaseOrderReport)]
    public async Task<IActionResult> GetPurchaseOrderReport(
        [FromQuery] GetPurchaseOrderReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null) // && blobFileResponse.Result.ContentType is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetDateWiseProductPurchaseReport)]
    public async Task<IActionResult> GetDateWiseProductPurchaseReport(
        [FromQuery] GetDateWiseProductPurchaseReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null) // && blobFileResponse.Result.ContentType is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetSupplierDateWiseProductPurchaseReport)]
    public async Task<IActionResult> GetSupplierDateWiseProductPurchaseReport(
        [FromQuery] GetSupplierDateWiseProductPurchaseReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetProductDateWisePurchaseReport)]
    public async Task<IActionResult> GetProductDateWisePurchaseReport(
        [FromQuery] GetProductDateWisePurchaseReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    #endregion

    #region Sales Reports
    [HttpGet(EndpointRoutes.Action_GetSalesOrderReport)]
    public async Task<IActionResult> GetSalesOrderReport(
       [FromQuery] GetSalesOrderReportQuery query
   )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null) // && blobFileResponse.Result.ContentType is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetDateWiseProductSalesReport)]
    public async Task<IActionResult> GetDateWiseProductSalesReport(
        [FromQuery] GetDateWiseProductSalesReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null) // && blobFileResponse.Result.ContentType is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetSupplierDateWiseProductSalesReport)]
    public async Task<IActionResult> GetSupplierDateWiseProductSalesReport(
        [FromQuery] GetSupplierDateWiseProductSalesReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetProductDateWiseSalesReport)]
    public async Task<IActionResult> GetProductDateWiseSalesReport(
        [FromQuery] GetProductDateWiseSalesReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }
    [HttpGet(EndpointRoutes.Action_GetCustomerDateWiseProductSalesReport)]
    public async Task<IActionResult> GetCustomerDateWiseProductSalesReport(
        [FromQuery] GetCustomerDateWiseProductSalesReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }
    [HttpGet(EndpointRoutes.Action_GetSalesmanDateWiseProductSalesReport)]
    public async Task<IActionResult> GetSalesmanDateWiseProductSalesReport(
        [FromQuery] GetSalesmanDateWiseProductSalesReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    #endregion

    #region Stock Reports
    [HttpGet(EndpointRoutes.Action_GetAvailableStockReport)]
    public async Task<IActionResult> GetAvailableStockReport(
        [FromQuery] GetAvailableStockReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null) // && blobFileResponse.Result.ContentType is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetLowStockAlertReport)]
    public async Task<IActionResult> GetLowStockAlertReport(
        [FromQuery] GetLowStockAlertReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    [HttpGet(EndpointRoutes.Action_GetProfitMarginReport)]
    public async Task<IActionResult> GetProfitMarginReport(
        [FromQuery] GetProfitMarginReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }
    [HttpGet(EndpointRoutes.Action_GetStockMovementReport)]
    public async Task<IActionResult> GetStockMovementReport(
        [FromQuery] GetStockMovementReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }
    [HttpGet(EndpointRoutes.Action_GetSupplierWiseAvailableStockReport)]
    public async Task<IActionResult> GetSupplierWiseAvailableStockReport(
        [FromQuery] GetSupplierWiseAvailableStockReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }
    [HttpGet(EndpointRoutes.Action_GetTopSellingProductsReport)]
    public async Task<IActionResult> GetTopSellingProductsReport(
        [FromQuery] GetTopSellingProductsReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }
    [HttpGet(EndpointRoutes.Action_GetWarehouseWiseAvailableStockReport)]
    public async Task<IActionResult> GetWarehouseWiseAvailableStockReport(
        [FromQuery] GetWarehouseWiseAvailableStockReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }
    [HttpGet(EndpointRoutes.Action_GetPurchaseSalesComparisonReport)]
    public async Task<IActionResult> GetPurchaseSalesComparisonReport(
        [FromQuery] GetPurchaseSalesComparisonReportQuery query
    )
    {
        var fileResponse = await _mediator.Send(query);
        if (fileResponse.IsSuccess && fileResponse.Result.Bytes is not null)
        {
            return File(
                fileResponse.Result.Bytes,
                fileResponse.Result.ReportName.GetContentType(),
                fileResponse.Result.ReportName
            );
        }
        return BadRequest();
    }

    #endregion

    #endregion

    #endregion
}
