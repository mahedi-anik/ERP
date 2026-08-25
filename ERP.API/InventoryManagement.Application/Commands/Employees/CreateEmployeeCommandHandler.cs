using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.HRM;
using Base.Domain.Enums;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Employees;

public class CreateEmployeeCommandHandler(
    ILogger<CreateEmployeeCommandHandler> logger,
    CreateEmployeeCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IEmployeeRepository repository,
    IStorageService storageService,
    IMapper mapper
) : IRequestHandler<CreateEmployeeCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        CreateEmployeeCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var employee = mapper.Map<Employee>(command);

            await repository.InsertAsync(employee);

            await SaveAdditionalInfos(command, employee);

            var employeeResponse = mapper.Map<EmployeeResponse>(employee);

            return ServiceResponse.BuildSuccessResponse(employeeResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    private async Task SaveAdditionalInfos(CreateEmployeeCommand command, Employee employee)
    {
        if (!string.IsNullOrEmpty(command.ImageURL?.FileStream))
        {
            var fileData = new BlobFile()
            {
                Directory = FileSubDirectoryTypeEnum.Employee.ToString(),
                Name = command.ImageURL?.FileName,
                FileStream = command.ImageURL?.FileStream,
            };

            fileData = await storageService.SaveFile(fileData);
            employee.ProfileImageUrl = fileData.Id;
        }
    }

    #endregion
}
