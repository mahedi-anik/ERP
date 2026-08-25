using AutoMapper;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.DTOs.Responses;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.Users;

public class GetLoggedInUserQueryHandler(
    ILogger<GetLoggedInUserQueryHandler> logger,
    GetLoggedInUserQueryValidator validator,
    IUserRepository userRepository,
    IAuthenticationContextProvider authenticationContext,
    IRoleRepository roleRepository,
    IFeatureRoleMapRepository featureRoleMapRepository,
    IFeatureModuleMapRepository featureModuleRepository,
    IAppModuleRepository appModuleRepository,
    IMapper mapper
) : IRequestHandler<GetLoggedInUserQuery, QueryRecordResponse<LoggedInUserResponse>>
{
    public async Task<QueryRecordResponse<LoggedInUserResponse>> Handle(
        GetLoggedInUserQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContext.GetAuthenticationContext();

        //Find user
        var user =
            await userRepository.FindAsync(authCtx.User.Id)
            ?? throw new InvalidDataException("User not found.");

        //Find User roles
        var userRoles = await roleRepository.GetRolesByUserId(user.Id);
        var roleIds = userRoles.Roles.Select(x => x.Id).ToArray();

        //Find features
        var featureIds = await featureRoleMapRepository.GetFeatureIdsByRoleIds(roleIds);

        //Find feature modules
        var featureModulesMaps = await featureModuleRepository.FilterAsync(f =>
            featureIds.Any(y => y == f.FeatureId)
        );
        var moduleIds = featureModulesMaps.Select(o => o.ModuleId).Distinct();

        //Prepare modules
        ModuleResponse[] userModuleResponse = await PrepareModuleResponse(
            featureModulesMaps,
            moduleIds
        );

        //var response = mapper.Map<LoggedInUserResponse>(user);

        //response.Roles = [.. userRoles.Roles.Select(x => x.Name)];
        //response.UserModules = userModuleResponse;

        var userResponse = mapper.Map<UserResponse>(user);
        //userResponse.Roles = userRoles.Roles.Select(x => x.Name).ToArray();

        var response = new LoggedInUserResponse(userResponse, userModuleResponse);

        return QueryRecordResponse<LoggedInUserResponse>.BuildSuccessResponse(
            response,
            authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    logger.LogError(ex, ex.Message);
        //    return Response
        //        .BuildQueryRecordResponse<LoggedInUserResponse>()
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

    private async Task<ModuleResponse[]> PrepareModuleResponse(
        List<FeatureModuleMap> featureModulesMaps,
        IEnumerable<string> moduleIds
    )
    {
        var modules = await appModuleRepository.FilterAsync(f => moduleIds.Any(y => y == f.Id));

        var userModuleResponse = MapModule(
            modules.Where(x => x.ParentModuleId == null),
            featureModulesMaps
        );

        return userModuleResponse;
    }

    private ModuleResponse[] MapModule(
        IEnumerable<AppModule> modules,
        List<FeatureModuleMap> featureModulesMaps
    )
    {
        var userModuleResponse = new List<ModuleResponse>();

        foreach (var module in modules)
        {
            var moduleResponse = new ModuleResponse()
            {
                ModuleId = module.Id,
                Title = module.Title,
                Path = module.Path,
                ParentModuleId = module.ParentModuleId,
                IsMenuItem = module.IsMenuItem,
                Icon = module.Icon,
                IconType = module.IconType,
                Order = module.Order,
                Features = featureModulesMaps
                    .Where(f => f.ModuleId == module.Id)
                    .Select(y => y.FeatureId)
                    .ToArray(),
            };
            if (module.ChildModules is not null && module.ChildModules.Any())
            {
                moduleResponse.ChildModules = MapModule(
                    module.ChildModules.AsEnumerable(),
                    featureModulesMaps
                );
            }

            userModuleResponse.Add(moduleResponse);
        }

        return userModuleResponse.ToArray();
    }
}
