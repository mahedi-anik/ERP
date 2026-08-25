using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Employees;

public class GetEmployeeQueryHandler(
    ILogger<GetEmployeeQueryHandler> logger,
    GetEmployeeQueryValidator validator,
    IEmployeeRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetEmployeeQuery, QueryRecordResponse<EmployeeResponse>>
{
    #region Methods
    public async Task<QueryRecordResponse<EmployeeResponse>> Handle(
        GetEmployeeQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.FindAsync(request.Id);
            var employeeResponse = mapper.Map<EmployeeResponse>(result);

            return QueryRecordResponse<EmployeeResponse>.BuildSuccessResponse(
                employeeResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordResponse<EmployeeResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
    #endregion
}
