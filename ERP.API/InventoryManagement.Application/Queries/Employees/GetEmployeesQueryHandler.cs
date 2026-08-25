using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Employees;

public class GetEmployeesQueryHandler(
    ILogger<GetEmployeesQueryHandler> logger,
    GetEmployeesQueryValidator validator,
    IEmployeeRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetEmployeesQuery, QueryRecordsResponse<EmployeeResponse>>
{
    public async Task<QueryRecordsResponse<EmployeeResponse>> Handle(
        GetEmployeesQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetEmployees(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var employeeResponse = mapper.Map<EmployeeResponse[]>(result.employees);

            return QueryRecordsResponse<EmployeeResponse>.BuildSuccessResponse(
                count: result.Count,
                records: employeeResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<EmployeeResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
