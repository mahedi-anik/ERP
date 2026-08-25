using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Suppliers;

public class GetSuppliersQueryHandler(
    ILogger<GetSuppliersQueryHandler> logger,
    GetSuppliersQueryValidator validator,
    ISupplierRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetSuppliersQuery, QueryRecordsResponse<SupplierResponse>>
{
    public async Task<QueryRecordsResponse<SupplierResponse>> Handle(
        GetSuppliersQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetSuppliers(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var supplierResponse = mapper.Map<SupplierResponse[]>(result.suppliers);

            return QueryRecordsResponse<SupplierResponse>.BuildSuccessResponse(
                count: result.Count,
                records: supplierResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<SupplierResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
