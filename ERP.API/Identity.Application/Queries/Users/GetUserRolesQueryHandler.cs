using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using Identity.Application.Queries.Roles;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Users;

public class GetUserRolesQueryHandler(
    ILogger<GetRolesQueryHandler> logger,
    GetUserRolesQueryValidator validator,
    IRoleRepository roleRepository,
    IAuthenticationContextProvider authenticationContext
) : IRequestHandler<GetUserRolesQuery, QueryRecordsResponse<AppRole>>
{
    public async Task<QueryRecordsResponse<AppRole>> Handle(
        GetUserRolesQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContext.GetAuthenticationContext();
        var result = await roleRepository.GetRolesByUserId(request.UserId);

        // Filter out built-in roles
        result.Roles = [.. result.Roles.Where(x => !BuiltInRoles.AllRoles.Contains(x.Id))];

        return QueryRecordsResponse<AppRole>.BuildSuccessResponse(
            count: result.Count,
            records: result.Roles,
            authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    logger.LogError(ex, ex.Message);

        //    return Response
        //        .BuildQueryRecordsResponse<AppRole>()
        //        .BuildErrorResponse(
        //            Response
        //                .BuildErrorResponse()
        //                .BuildExternalError(
        //                    ex.Message,
        //                    authenticationContext.GetAuthenticationContext().RequestUri
        //                )
        //        );
        //}
    }
}
