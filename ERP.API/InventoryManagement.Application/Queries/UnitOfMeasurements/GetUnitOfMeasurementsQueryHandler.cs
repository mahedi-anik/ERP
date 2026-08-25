using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.UnitOfMeasurements;

public class GetUnitOfMeasurementsQueryHandler(
    ILogger<GetUnitOfMeasurementsQueryHandler> logger,
    GetUnitOfMeasurementsQueryValidator validator,
    IUnitOfMeasurementRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetUnitOfMeasurementsQuery, QueryRecordsResponse<UnitOfMeasurementResponse>>
{
    public async Task<QueryRecordsResponse<UnitOfMeasurementResponse>> Handle(
        GetUnitOfMeasurementsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetUnitOfMeasurements(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var uomResponse = mapper.Map<UnitOfMeasurementResponse[]>(result.unitOfMeasurements);

            return QueryRecordsResponse<UnitOfMeasurementResponse>.BuildSuccessResponse(
                count: result.Count,
                records: uomResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<UnitOfMeasurementResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
