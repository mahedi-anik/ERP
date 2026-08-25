using AutoMapper;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Services.IServices;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Stock;

public class GetStockAvailabilityQueryHandler(
    ILogger<GetStockAvailabilityQueryHandler> logger,
    GetStockAvailabilityQueryValidator validator,
    IStockQueryService stockQueryService,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetStockAvailabilityQuery, StockAvailabilityResponse>
{
    public async Task<StockAvailabilityResponse> Handle(
        GetStockAvailabilityQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var result = await stockQueryService.GetStockAvailability(
                request.ProductId,
                request.BranchId);

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }
}
