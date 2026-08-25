using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Suppliers;

public class GetSupplierQueryHandler(
    ILogger<GetSupplierQueryHandler> logger,
    GetSupplierQueryValidator validator,
    ISupplierRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetSupplierQuery, QueryRecordResponse<SupplierResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<SupplierResponse>> Handle(
        GetSupplierQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var supplierResponse = mapper.Map<SupplierResponse>(result);

            return QueryRecordResponse<SupplierResponse>.BuildSuccessResponse(
                supplierResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<SupplierResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
