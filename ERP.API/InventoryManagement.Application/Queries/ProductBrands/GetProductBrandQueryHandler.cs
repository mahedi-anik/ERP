using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.ProductBrands;

public class GetProductBrandQueryHandler(
    ILogger<GetProductBrandQueryHandler> logger,
    GetProductBrandQueryValidator validator,
    IProductBrandRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetProductBrandQuery, QueryRecordResponse<ProductBrandResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<ProductBrandResponse>> Handle(
        GetProductBrandQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var brandResponse = mapper.Map<ProductBrandResponse>(result);

            return QueryRecordResponse<ProductBrandResponse>.BuildSuccessResponse(
                brandResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<ProductBrandResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
