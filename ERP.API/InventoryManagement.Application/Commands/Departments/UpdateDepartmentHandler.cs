using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.HRM;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Departments;

public class UpdateDepartmentHandler(
    ILogger<UpdateDepartmentHandler> logger,
    UpdateDepartmentValidator validator,
    IDepartmentRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IMapper mapper
) : IRequestHandler<UpdateDepartmentCommand, ServiceResponse>
{

    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateDepartmentCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();
            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var department = mapper.Map<Department>(
                command
            );

            var result = await repository.UpdateDepartment(department);
            var departmentResponse = mapper.Map<BranchResponse>(result);

            return ServiceResponse.BuildSuccessResponse(
                departmentResponse,
                authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }
    #endregion
}
