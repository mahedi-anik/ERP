using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Base.Shared.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Users;

public class GetUserQueryHandler(
    ILogger<GetUserQueryHandler> logger,
    GetUserQueryValidator validator,
    IGenericRepository repository,
    IAuthenticationContextProvider authenticationContext,
    IMapper mapper
) : IRequestHandler<GetUserQuery, QueryRecordResponse<UserResponse>>
{
    public async Task<QueryRecordResponse<UserResponse>> Handle(
        GetUserQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContext.GetAuthenticationContext();

        Func<IQueryable<AppUser>, IIncludableQueryable<AppUser, object>> includes = query =>
            query.Include(r => r.UserRoles).ThenInclude(i => i.Role);

        var result = await repository.FindAsync(id: request.Id, includes: includes);

        if (result.UserRoles is not null && result.UserRoles.Count > 0)
        {
            // Filter out built-in roles
            result.UserRoles =
            [
                .. result.UserRoles.Where(x => !BuiltInRoles.AllRoles.Contains(x.RoleId)),
            ];
        }

        var response = mapper.Map<UserResponse>(result);

        return QueryRecordResponse<UserResponse>.BuildSuccessResponse(
            result: response,
            requestUri: authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordResponse<UserResponse>().BuildErrorResponse(
        //        Response.BuildErrorResponse().BuildExternalError(ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri));
        //}
    }
}
