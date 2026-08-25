using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationsQueryHandler(
    ILogger<GetDesignationsQueryHandler> logger,
    GetDesignationsQueryValidator validator,
    IDesignationRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetDesignationsQuery, QueryRecordsResponse<DesignationResponse>>
{
    public async Task<QueryRecordsResponse<DesignationResponse>> Handle(
        GetDesignationsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetDesignations(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var designationResponse = mapper.Map<DesignationResponse[]>(result.designations);

            return QueryRecordsResponse<DesignationResponse>.BuildSuccessResponse(
                count: result.Count,
                records: designationResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<DesignationResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
