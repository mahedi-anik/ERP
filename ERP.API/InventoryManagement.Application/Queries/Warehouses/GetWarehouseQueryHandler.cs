using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Warehouses;

public class GetWarehouseQueryHandler(
    ILogger<GetWarehouseQueryHandler> logger,
    GetWarehouseQueryValidator validator,
    IWarehouseRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetWarehouseQuery, QueryRecordResponse<WarehouseResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<WarehouseResponse>> Handle(
        GetWarehouseQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var warehouseResponse = mapper.Map<WarehouseResponse>(result);

            return QueryRecordResponse<WarehouseResponse>.BuildSuccessResponse(
                warehouseResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<WarehouseResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
