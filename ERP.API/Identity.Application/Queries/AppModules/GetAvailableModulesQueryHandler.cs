using System.Linq.Expressions;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Identity.Application.DTOs.Responses;
using Identity.Application.Repositories.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.AppModules;

public class GetAvailableModulesQueryHandler(
    ILogger<GetAvailableModulesQueryHandler> logger,
    GetAvailableModulesQueryValidator validator,
    IGenericRepository repository,
    IFeatureModuleMapRepository featureModuleRepository,
    IAuthenticationContextProvider authenticationContextProvider
) : IRequestHandler<GetAvailableModulesQuery, QueryRecordsResponse<ModuleResponse>>
{
    #region Methods

    public async Task<QueryRecordsResponse<ModuleResponse>> Handle(
        GetAvailableModulesQuery request,
        CancellationToken cancellationToken
    )
    {
        //try
        //{
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        validationResult.EnsureValidation();

        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var appModules = await GetAvailableModules(request);

        var result = PrepareResponse(appModules);

        return QueryRecordsResponse<ModuleResponse>.BuildSuccessResponse(
            count: result.Count,
            records: [.. result],
            authCtx.RequestUri
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(ex, ex.Message);
        //    return Response.BuildQueryRecordsResponse<Role>().BuildErrorResponse(Response.BuildErrorResponse().BuildExternalError(ex.Message, _authenticationContextProvider.GetAuthenticationContext().RequestUri));
        //}
    }

    private async Task<List<AppModule>> GetAvailableModules(GetAvailableModulesQuery query)
    {
        Expression<Func<AppModule, bool>> dataFilters;
        Func<IQueryable<AppModule>, IIncludableQueryable<AppModule, object>> includes;

        var securityContext = authenticationContextProvider.GetAuthenticationContext();

        if (!query.OrganizationId.IsNullOrBlank() || !securityContext.IsSuperAdminUser())
        {
            var organizationId = !query.OrganizationId.IsNullOrBlank()
                ? query.OrganizationId
                : securityContext.User.OrganizationId;

            var organizationFeatureSubscription =
                await repository.FindAllAsync<OrganizationFeatureMap>(x =>
                    x.OrganizationId == organizationId
                );

            var featureIds = organizationFeatureSubscription
                .Records.Select(x => x.FeatureId)
                .ToArray();

            //Find feature modules
            var featureModulesMaps = await featureModuleRepository.FilterAsync(f =>
                featureIds.Any(y => y == f.FeatureId)
            );
            var moduleIds = featureModulesMaps.Select(o => o.ModuleId).Distinct();

            dataFilters = x => moduleIds.Contains(x.Id); //x.ModuleFeatures.Any(mf => featureIds.Contains(mf.Id));

            includes = query =>
                query
                    .Include(r => r.ModuleFeatures.Where(x => featureIds.Contains(x.Id)))
                    .ThenInclude(i => i.Feature);
        }
        //If super admin then load all the AppModules of the system.
        else
        {
            dataFilters = x => x.Id != null;
            includes = query => query.Include(r => r.ModuleFeatures).ThenInclude(i => i.Feature);
        }

        var (_, Records) = await repository.FindAllAsync(
            dataFilters: dataFilters,
            includes: includes
        );

        return Records;
    }

    public static List<ModuleResponse> PrepareResponse(List<AppModule> appModules)
    {
        var result = new List<ModuleResponse>();

        foreach (var appModule in appModules)
        {
            var moduleResponse = new ModuleResponse()
            {
                Title = appModule.Title,
                Path = appModule.Path,
                ParentModuleId = appModule.ParentModuleId,
                Order = appModule.Order,
                IsMenuItem = appModule.IsMenuItem,
                Icon = appModule.Icon,
                IconType = appModule.IconType,
                ModuleId = appModule.Id,
                Features = appModule.ModuleFeatures.Select(x => x.FeatureId).ToArray(),
            };

            result.Add(moduleResponse);
        }

        return result;
    }

    #endregion
}
