using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.DTOs.Responses;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Roles;

public class GetRoleQueryHandler(
    ILogger<GetRoleQueryHandler> logger,
    GetRoleQueryValidator validator,
    IRoleRepository roleRepository,
    IAuthenticationContextProvider authenticationContext,
    IMapper mapper
) : IRequestHandler<GetRoleQuery, QueryRecordResponse<RoleResponse>>
{
    public async Task<QueryRecordResponse<RoleResponse>> Handle(
        GetRoleQuery request,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContext.GetAuthenticationContext();

        // Decide whether to include FeatureRoleMaps or not
        Func<IQueryable<AppRole>, IIncludableQueryable<AppRole, object>> includes = query =>
            query.Include(r => r.FeatureRoleMaps);

        var result = await roleRepository.FindAsync(x => x.Id == request.Id, includes);

        var response = mapper.Map<RoleResponse>(result);

        return QueryRecordResponse<RoleResponse>.BuildSuccessResponse(
            result: response,
            requestUri: authCtx.RequestUri
        );
    }
}
