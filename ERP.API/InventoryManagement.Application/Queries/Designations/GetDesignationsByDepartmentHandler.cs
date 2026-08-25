using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Designations;

public class GetDesignationsByDepartmentHandler(
    ILogger<GetDesignationsByDepartmentHandler> logger,
    GetDesignationsByDepartmentValidator validator,
    IDesignationRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetDesignationsByDepartmentQuery, QueryRecordsResponse<DesignationResponse>>
{
    #region Methods
    public async Task<QueryRecordsResponse<DesignationResponse>> Handle(
        GetDesignationsByDepartmentQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetDesignationsByDepartment(
                departmentId: request.DepartmentId
            );

            var count = result.Count;
            var designationsResponse = mapper.Map<DesignationResponse[]>(result.designations);

            return QueryRecordsResponse<DesignationResponse>.BuildSuccessResponse(
                count: count,
                records: designationsResponse,
                requestUri: authCtx.RequestUri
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
    #endregion
}
