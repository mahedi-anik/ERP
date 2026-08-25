using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingByOrganizationIdQueryHandler(
    ILogger<GetOrganizationSettingByOrganizationIdQueryHandler> logger,
    IValidator<GetOrganizationSettingByOrganizationIdQuery> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository,
    IMapper mapper
)
    : IRequestHandler<
        GetOrganizationSettingByOrganizationIdQuery,
        QueryRecordResponse<OrganizationSettingResponse>
    >
{
    #region Methods

    public async Task<QueryRecordResponse<OrganizationSettingResponse>> Handle(
        GetOrganizationSettingByOrganizationIdQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var organizationSetting = await GetOrganizationSetting(query);

        if (organizationSetting is null)
        {
            organizationSetting = new OrganizationSetting()
            {
                OrganizationId = query.OrganizationId,
                ScheduleGenerationMode = ScheduleGenerationMode.Auto,
            };

            await genericRepository.InsertAsync(organizationSetting);

            organizationSetting = await GetOrganizationSetting(query);
        }

        var response = mapper.Map<OrganizationSettingResponse>(organizationSetting);

        return QueryRecordResponse<OrganizationSettingResponse>.BuildSuccessResponse(
            result: response,
            requestUri: securityContext.RequestUri.ToString()
        );
    }

    private async Task<OrganizationSetting> GetOrganizationSetting(
        GetOrganizationSettingByOrganizationIdQuery query
    )
    {
        // Decide whether to include FeatureRoleMaps or not
        Func<
            IQueryable<OrganizationSetting>,
            IIncludableQueryable<OrganizationSetting, object>
        > includes = query => query.Include(r => r.Organization);

        var organizationSettings = await genericRepository.FindAsync(
            dataFilters: x => x.OrganizationId == query.OrganizationId,
            includes: includes
        );
        return organizationSettings;
    }

    #endregion
}
