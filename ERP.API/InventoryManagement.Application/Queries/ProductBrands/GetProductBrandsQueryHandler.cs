using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.ProductBrands;

public class GetProductBrandsQueryHandler(
    ILogger<GetProductBrandsQueryHandler> logger,
    GetProductBrandsQueryValidator validator,
    IProductBrandRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetProductBrandsQuery, QueryRecordsResponse<ProductBrandResponse>>
{
    public async Task<QueryRecordsResponse<ProductBrandResponse>> Handle(
        GetProductBrandsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetProductBrands(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var brandResponse = mapper.Map<ProductBrandResponse[]>(result.productBrands);

            return QueryRecordsResponse<ProductBrandResponse>.BuildSuccessResponse(
                count: result.Count,
                records: brandResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<ProductBrandResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
