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

namespace Identity.Application.Queries.OrganizationScheduleGenerationRules;

public class GetOrganizationScheduleGenerationRuleQueryHandler(
    ILogger<GetOrganizationScheduleGenerationRuleQueryHandler> logger,
    IValidator<GetOrganizationScheduleGenerationRuleQuery> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository,
    IMapper mapper
)
    : IRequestHandler<
        GetOrganizationScheduleGenerationRuleQuery,
        QueryRecordResponse<ScheduleGenerationRuleResponse>
    >
{
    #region Methods

    public async Task<QueryRecordResponse<ScheduleGenerationRuleResponse>> Handle(
        GetOrganizationScheduleGenerationRuleQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        // Decide whether to include FeatureRoleMaps or not
        Func<
            IQueryable<OrganizationScheduleGenerationRule>,
            IIncludableQueryable<OrganizationScheduleGenerationRule, object>
        > includes = query => query.Include(r => r.Organization);

        var organizationPaymentRule = await genericRepository.FindAsync(
            id: query.Id,
            includes: includes
        );

        var response = mapper.Map<ScheduleGenerationRuleResponse>(organizationPaymentRule);

        return QueryRecordResponse<ScheduleGenerationRuleResponse>.BuildSuccessResponse(
            result: response,
            requestUri: securityContext.RequestUri.ToString()
        );
    }

    #endregion
}
