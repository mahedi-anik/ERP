using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Warehouses;

public class GetWarehousesQueryHandler(
    ILogger<GetWarehousesQueryHandler> logger,
    GetWarehousesQueryValidator validator,
    IWarehouseRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetWarehousesQuery, QueryRecordsResponse<WarehouseResponse>>
{
    public async Task<QueryRecordsResponse<WarehouseResponse>> Handle(
        GetWarehousesQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetWarehouses(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var warehouseResponse = mapper.Map<WarehouseResponse[]>(result.warehouses);

            return QueryRecordsResponse<WarehouseResponse>.BuildSuccessResponse(
                count: result.Count,
                records: warehouseResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<WarehouseResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
