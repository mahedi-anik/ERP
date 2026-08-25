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

public class UpdateEmployeeCommandHandler(
    ILogger<UpdateEmployeeCommandHandler> logger,
    UpdateEmployeeCommandValidator validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IStorageService storageService,
    IEmployeeRepository repository,
    IMapper mapper
) : IRequestHandler<UpdateEmployeeCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateEmployeeCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var employee = await repository.FindAsync(command.Id);

            mapper.Map(command, employee);

            await repository.UpdateAsync(employee);

            await SaveAdditionalInformation(command, employee);

            var employeeResponse = mapper.Map<EmployeeResponse>(employee);

            return ServiceResponse.BuildSuccessResponse(employeeResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    private async Task SaveAdditionalInformation(UpdateEmployeeCommand command, Employee employee)
    {
        var profileImage = command.ImageURL;

        if (!string.IsNullOrEmpty(profileImage?.FileStream))
        {
            var fileData = new BlobFile()
            {
                Id = employee.ProfileImageUrl ?? Guid.NewGuid().ToString(),
                Directory = FileSubDirectoryTypeEnum.Employee.ToString(),
                Name = profileImage.FileName,
                Extension = profileImage.FileType,
                FileStream = profileImage.FileStream,
            };
            fileData = await storageService.SaveFile(fileData);
            employee.ProfileImageUrl = fileData.Id;
        }

    }

    #endregion
}
