using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.UnitOfMeasurements;

public class GetUnitOfMeasurementQueryHandler(
    ILogger<GetUnitOfMeasurementQueryHandler> logger,
    GetUnitOfMeasurementQueryValidator validator,
    IUnitOfMeasurementRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetUnitOfMeasurementQuery, QueryRecordResponse<UnitOfMeasurementResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<UnitOfMeasurementResponse>> Handle(
        GetUnitOfMeasurementQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var uomResponse = mapper.Map<UnitOfMeasurementResponse>(result);

            return QueryRecordResponse<UnitOfMeasurementResponse>.BuildSuccessResponse(
                uomResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<UnitOfMeasurementResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
