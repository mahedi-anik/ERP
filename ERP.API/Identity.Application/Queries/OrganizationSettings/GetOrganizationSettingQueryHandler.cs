using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingQueryHandler(
    ILogger<GetOrganizationSettingQueryHandler> logger,
    IValidator<GetOrganizationSettingQuery> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository,
    IMapper mapper
) : IRequestHandler<GetOrganizationSettingQuery, QueryRecordResponse<OrganizationSettingResponse>>
{
    #region Methods

    public async Task<QueryRecordResponse<OrganizationSettingResponse>> Handle(
        GetOrganizationSettingQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        // Decide whether to include FeatureRoleMaps or not
        Func<
            IQueryable<OrganizationSetting>,
            IIncludableQueryable<OrganizationSetting, object>
        > includes = query => query.Include(r => r.Organization);

        var organizationSettings = await genericRepository.FindAsync(
            id: query.Id,
            includes: includes
        );

        var response = mapper.Map<OrganizationSettingResponse>(organizationSettings);

        return QueryRecordResponse<OrganizationSettingResponse>.BuildSuccessResponse(
            result: response,
            requestUri: securityContext.RequestUri.ToString()
        );
    }

    #endregion
}
