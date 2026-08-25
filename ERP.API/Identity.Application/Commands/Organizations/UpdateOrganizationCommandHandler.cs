using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using Identity.Application.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Commands.Organizations;

public class UpdateOrganizationCommandHandler(
    ILogger<UpdateOrganizationCommandHandler> logger,
    IValidator<UpdateOrganizationCommand> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository,
    IStorageService storageService,
    IOrganizationFeatureService organizationFeatureService
) : IRequestHandler<UpdateOrganizationCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        UpdateOrganizationCommand command,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            await genericRepository.BeginTransactionAsync();

            var organization = await genericRepository.FindAsync<Organization>(x =>
                x.Id == command.Id
            );
            ClassExtensions.MapProperties(
                source: command,
                destination: organization,
                excludedProperties: [nameof(Organization.Avatar)]
            );

            await SaveAvatar(command: command, organization: organization);

            await genericRepository.UpdateAsync(organization);

            await organizationFeatureService.AddOrUpdateOrganizationFeatureMaps(
                organization,
                command.Features
            );

            await genericRepository.CommitAsync();

            var response = new OrganizationResponse(organization);

            return ServiceResponse.BuildSuccessResponse(
                result: response,
                requestUri: securityContext.RequestUri
            );
        }
        catch (Exception ex)
        {
            await genericRepository.RollbackAsync();
            logger.LogError(ex, "{Message}", ex.Message);

            throw;
        }
    }

    private async Task SaveAvatar(AddOrganizationCommand command, Organization organization)
    {
        if (!string.IsNullOrEmpty(command.Avatar?.FileStream))
        {
            var fileData = new BlobFile()
            {
                Directory = FileSubDirectoryTypeEnum.Member.ToString(),
                Name = command.Avatar?.FileName,
                FileStream = command.Avatar?.FileStream,
            };

            fileData = await storageService.SaveFile(fileData);
            organization.Avatar = fileData.Id;
        }
    }

    #endregion
}
