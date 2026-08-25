using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Queries.Departments;

public class GetDepartmentsQueryHandler(
    ILogger<GetDepartmentsQueryHandler> logger,
    GetDepartmentsQueryValidator validator,
    IDepartmentRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<GetDepartmentsQuery, QueryRecordsResponse<DepartmentResponse>>
{
    public async Task<QueryRecordsResponse<DepartmentResponse>> Handle(
        GetDepartmentsQuery request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();
            var result = await repository.GetDepartments(
                searchTerm: request.SearchTerm,
                pageIndex: request.PageIndex,
                pageSize: request.PageSize
            );

            var departmentResponse = mapper.Map<DepartmentResponse[]>(result.departments);

            return QueryRecordsResponse<DepartmentResponse>.BuildSuccessResponse(
                count: result.Count,
                records: departmentResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return QueryRecordsResponse<DepartmentResponse>.BuildErrorResponse(
                authenticationContextProvider.GetAuthenticationContext().RequestUri,
                ex.Message
            );
        }
    }
}
