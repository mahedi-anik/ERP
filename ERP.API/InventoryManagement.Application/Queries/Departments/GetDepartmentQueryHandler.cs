using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Departments;

public class GetDepartmentQueryHandler(
    ILogger<GetDepartmentQueryHandler> logger,
    GetDepartmentQueryValidator validator,
    IDepartmentRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetDepartmentQuery, QueryRecordResponse<DepartmentResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<DepartmentResponse>> Handle(
        GetDepartmentQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var departmentResponse = mapper.Map<DepartmentResponse>(result);

            return QueryRecordResponse<DepartmentResponse>.BuildSuccessResponse(
                departmentResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<DepartmentResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
