using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.Company;
using Base.Domain.Enums;
using InventoryManagement.Application.DTOs.Response;
using InventoryManagement.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Application.Commands.Companies;

public class UpdateCompanyHandler(
    ILogger<UpdateCompanyHandler> logger,
    UpdateCompanyValidator validator,
    ICompanyRepository repository,
    IAuthenticationContextProvider authenticationContextProvider,
    IStorageService storageService,
    IMapper mapper
) : IRequestHandler<UpdateCompanyCommand, ServiceResponse>
{

    #region Methods
    public async Task<ServiceResponse> Handle(
        UpdateCompanyCommand command,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var authCtx = authenticationContextProvider.GetAuthenticationContext();

            var company = await repository.FindAsync(command.Id);

            mapper.Map(command, company);

            await repository.UpdateAsync(company);

            await SaveAdditionalInformation(command, company);

            var companyResponse = mapper.Map<CompanyResponse>(company);

            return ServiceResponse.BuildSuccessResponse(companyResponse, authCtx.RequestUri);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            return ServiceResponse.BuildErrorResponse(ex.Message);
        }
    }

    private async Task SaveAdditionalInformation(UpdateCompanyCommand command, Company company)
    {
        var profileImage = command.ImageURL;

        if (!string.IsNullOrEmpty(profileImage?.FileStream))
        {
            var fileData = new BlobFile()
            {
                Id = company.LogoPath ?? Guid.NewGuid().ToString(),
                Directory = FileSubDirectoryTypeEnum.Company.ToString(),
                Name = profileImage.FileName,
                Extension = profileImage.FileType,
                FileStream = profileImage.FileStream,
            };
            fileData = await storageService.SaveFile(fileData);
            company.LogoPath = fileData.Id;
        }

    }

    #endregion
}
