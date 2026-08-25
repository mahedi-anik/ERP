using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Products;

public class GetProductQueryHandler(
    ILogger<GetProductQueryHandler> logger,
    GetProductQueryValidator validator,
    IProductRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetProductQuery, QueryRecordResponse<ProductResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<ProductResponse>> Handle(
        GetProductQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var productResponse = mapper.Map<ProductResponse>(result);

            return QueryRecordResponse<ProductResponse>.BuildSuccessResponse(
                productResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<ProductResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
