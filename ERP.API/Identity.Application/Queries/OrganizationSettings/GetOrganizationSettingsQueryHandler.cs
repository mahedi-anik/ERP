using System.Linq.Expressions;
using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.OrganizationSettings;

public class GetOrganizationSettingsQueryHandler(
    IValidator<GetOrganizationSettingsQuery> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository,
    IMapper mapper
) : IRequestHandler<GetOrganizationSettingsQuery, QueryRecordsResponse<OrganizationSettingResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<OrganizationSettingResponse>> Handle(
        GetOrganizationSettingsQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var datafilters = MapDataFilters(query);

        var (Count, Records) = await genericRepository.FindManyAsync(
            dataFilters: datafilters,
            pageIndex: query.PageIndex,
            pageSize: query.PageSize,
            sortOrder: query.SortOrder,
            sortField: query.SortField
        );

        var responses = new List<OrganizationSettingResponse>();

        if (Count > 0)
        {
            foreach (var record in Records)
            {
                var response = mapper.Map<OrganizationSettingResponse>(record);

                responses.Add(response);
            }
        }

        return QueryRecordsResponse<OrganizationSettingResponse>.BuildSuccessResponse(
            count: Count,
            records: [.. responses],
            requestUri: securityContext.RequestUri
        );
    }

    private static Expression<Func<OrganizationSetting, bool>> MapDataFilters(
        GetOrganizationSettingsQuery query
    )
    {
        Expression<Func<OrganizationSetting, bool>> dataFilters = null;

        if (!query.OrganizationId.IsNullOrBlank())
            dataFilters = dataFilters.And(x => x.OrganizationId == query.OrganizationId);

        return dataFilters;
    }

    #endregion
}
