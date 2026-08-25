using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.BlobModule;
using Base.Domain.Entities.Identity;
using Base.Domain.Entities.MasterData;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Organizations;

public class GenericGetOrganizationQueryHandler(
    ILogger<GenericGetOrganizationQueryHandler> logger,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository repository,
    IStorageService storageService
) : IRequestHandler<GenericGetOrganizationQuery, QueryRecordResponse<OrganizationResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<OrganizationResponse>> Handle(
        GenericGetOrganizationQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        //try
        //{

        // Decide whether to include FeatureRoleMaps or not
        Func<IQueryable<Organization>, IIncludableQueryable<Organization, object>> includes =
            query =>
                query
                    .Include(r => r.FeatureMaps)
                    .Include(r => r.OrganizationSetting)
                    .Include(r => r.ScheduleGenerationRules);

        var organization = await repository.FindAsync(id: query.Id, includes: includes);

        var response = new OrganizationResponse(organization)
        {
            OrganizationSetting = ClassExtensions.Map<OrganizationSettingResponse>(
                organization.OrganizationSetting
            ),
            ScheduleGenerationRules =
            [
                .. ClassExtensions.MapList<ScheduleGenerationRuleResponse>(
                    sourceList: organization.ScheduleGenerationRules,
                    excludedProperties: [nameof(ScheduleGenerationRuleResponse.Organization)]
                ),
            ],
        };

        if (organization != null && !string.IsNullOrEmpty(organization.Avatar))
        {
            var (file, fileStream) = await storageService.GetFileStream(organization.Avatar);

            if (file is not null)
            {
                file.FileStream = fileStream;

                response.Avatar = ClassExtensions.Map<FileUploadResponse>(
                    source: file,
                    propertyMappings: new Dictionary<string, string>
                    {
                        { nameof(BlobFile.Name), nameof(FileUploadResponse.FileName) },
                        { nameof(BlobFile.Extension), nameof(FileUploadResponse.FileType) },
                    }
                );
            }
        }

        var organizationUsageStatistics =
            await repository.FindAllAsync<OrganizationUsageStatistics>(x =>
                x.OrganizationId == organization.Id
            );

        if (organizationUsageStatistics.Count > 0)
            response.SubscriptionCounts = organizationUsageStatistics
                .Records.Select(x => new FieldCount(x.FieldName, x.FieldCount))
                .ToArray();

        return QueryRecordResponse<OrganizationResponse>.BuildSuccessResponse(
            result: response,
            requestUri: securityContext.RequestUri.ToString()
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, "{Message}", ex.Message);

        //    return Response.BuildQueryRecordResponse<OrganizationUsageStatisticsResponse>().BuildErrorResponse(
        //        errors: ErrorResponse.BuildExternalError(ex.Message),
        //        requestUri: securityContext.RequestUri.ToString());
        //}
    }

    #endregion
}
