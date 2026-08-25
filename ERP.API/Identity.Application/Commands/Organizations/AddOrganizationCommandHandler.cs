using Base.Application.DTOs;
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

public class AddOrganizationCommandHandler(
    ILogger<AddOrganizationCommandHandler> logger,
    IValidator<AddOrganizationCommand> validator,
    IGenericRepository genericRepository,
    IAuthenticationContextProvider securityContextProvider,
    IOrganizationFieldCountService organizationFieldCountService,
    IStorageService storageService,
    IOrganizationFeatureService organizationFeatureService
) : IRequestHandler<AddOrganizationCommand, ServiceResponse>
{
    #region Methods

    public async Task<ServiceResponse> Handle(
        AddOrganizationCommand command,
        CancellationToken cancellationToken
    )
    {
        var authCtx = securityContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            validationResult.EnsureValidation();

            var organization = new Organization() { CreatedBy = authCtx.User.Id };

            ClassExtensions.MapProperties(
                source: command,
                destination: organization,
                excludedProperties: [nameof(Organization.Avatar)]
            );

            organization.OrganizationSetting = new OrganizationSetting()
            {
                Organization = organization,
                OrganizationId = organization.Id,
                ScheduleGenerationMode = ScheduleGenerationMode.None,
            };

            await SaveAvatar(avatar: command.Avatar, organization: organization);

            await genericRepository.BeginTransactionAsync();

            genericRepository.Add(organization.OrganizationSetting);
            await genericRepository.InsertAsync(organization);

            await organizationFeatureService.AddOrUpdateOrganizationFeatureMaps(
                organization,
                command.Features
            );

            await AddOrganizationUsageStatistics(organization.Id);

            await genericRepository.CommitAsync();

            var response = new OrganizationResponse(organization);

            return ServiceResponse.BuildSuccessResponse(
                result: response,
                requestUri: authCtx.RequestUri
            );
        }
        catch (Exception ex)
        {
            await genericRepository.RollbackAsync();
            logger.LogError(ex, "{Message}", ex.Message);

            throw;
        }
    }

    private async Task SaveAvatar(FileUploadRequest? avatar, Organization organization)
    {
        if (avatar is not null && !string.IsNullOrEmpty(avatar.FileStream))
        {
            var fileData = new BlobFile()
            {
                Directory = FileSubDirectoryTypeEnum.Member.ToString(),
                Name = avatar.FileName,
                FileStream = avatar.FileStream,
            };

            fileData = await storageService.SaveFile(fileData);
            organization.Avatar = fileData.Id;
        }
    }

    private async Task AddOrganizationUsageStatistics(string organizationId)
    {
        // add new usage statistics data for the organization
        var fieldCounts = await organizationFieldCountService.PrepareFieldCounts(organizationId);

        var organizationStatistics = fieldCounts.Select(x => new OrganizationUsageStatistics()
        {
            OrganizationId = organizationId,
            FieldName = x.Field,
            FieldCount = x.Count,
        });

        await genericRepository.InsertRangeAsync(organizationStatistics);
    }

    #endregion
}
