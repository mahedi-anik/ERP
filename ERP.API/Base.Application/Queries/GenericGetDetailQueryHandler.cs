using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Base.Application.Queries;

public class GetUserQueryHandler(
    ILogger<GetUserQueryHandler> logger,
    GenericGetDetailQueryValidator validator,
    IGenericRepository repository,
    IAuthenticationContextProvider authenticationContext,
    IMapper mapper
) : IRequestHandler<GenericGetDetailQuery, QueryRecordResponse<UserResponse>>
{
    public async Task<QueryRecordResponse<UserResponse>> Handle(
        GenericGetDetailQuery query,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(query, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContext.GetAuthenticationContext();

        Func<IQueryable<AppUser>, IIncludableQueryable<AppUser, object>> includes = query =>
            query.Include(r => r.UserRoles).ThenInclude(i => i.Role);

        var result = await repository.FindAsync(id: query.Id, includes: includes);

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
