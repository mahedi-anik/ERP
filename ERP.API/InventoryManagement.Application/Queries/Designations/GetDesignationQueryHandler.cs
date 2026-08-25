using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationQueryHandler(
    ILogger<GetDesignationQueryHandler> logger,
    GetDesignationQueryValidator validator,
    IDesignationRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetDesignationQuery, QueryRecordResponse<DesignationResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<DesignationResponse>> Handle(
        GetDesignationQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var designationResponse = mapper.Map<DesignationResponse>(result);

            return QueryRecordResponse<DesignationResponse>.BuildSuccessResponse(
                designationResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<DesignationResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
