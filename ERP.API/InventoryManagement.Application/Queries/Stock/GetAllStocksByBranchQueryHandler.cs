using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.IServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Stock;

public class GetAllStocksByBranchQueryHandler(
    ILogger<GetAllStocksByBranchQueryHandler> logger,
    GetAllStocksByBranchQueryValidator validator,
    IStockQueryService stockQueryService,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<GetAllStocksByBranchQuery, List<StockAvailabilityResponse>>
{
    public async Task<List<StockAvailabilityResponse>> Handle(
        GetAllStocksByBranchQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var result = await stockQueryService.GetAllStocksByBranch(request.BranchId);
            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }
}