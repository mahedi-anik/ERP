using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using FluentValidation;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.IServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Stock;

public class GetLowStockProductsHandler(
    ILogger<GetLowStockProductsHandler> logger,
    GetLowStockProductsValidator validator,
    IStockQueryService stockQueryService,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<GetLowStockProductsQuery, List<StockAvailabilityResponse>>
{
    public async Task<List<StockAvailabilityResponse>> Handle(
        GetLowStockProductsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var result = await stockQueryService.GetLowStockProducts(
                request.BranchId,
                request.Threshold);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting low stock products for branch {BranchId}", request.BranchId);
            throw;
        }
    }
}