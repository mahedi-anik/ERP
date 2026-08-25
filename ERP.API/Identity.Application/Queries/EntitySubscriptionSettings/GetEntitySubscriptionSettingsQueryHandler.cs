using System.Linq.Expressions;
using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class GetEntitySubscriptionSettingsQueryHandler(
    ILogger<GetEntitySubscriptionSettingsQueryHandler> logger,
    IValidator<GetEntitySubscriptionSettingsQuery> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IGenericRepository genericRepository
)
    : IRequestHandler<
        GetEntitySubscriptionSettingsQuery,
        QueryRecordsResponse<EntitySubscriptionSettingResponse>
    >
{
    #region Methods

    public async Task<QueryRecordsResponse<EntitySubscriptionSettingResponse>> Handle(
        GetEntitySubscriptionSettingsQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = authenticationContextProvider.GetAuthenticationContext();

        try
        {
            var validationResult = await validator.ValidateAsync(
                instance: query,
                cancellation: cancellationToken
            );
            validationResult.EnsureValidation();

            var dataFilters = MapDataFilters(query: query);

            var (Count, Records) = await genericRepository.FindManyAsync(
                dataFilters: dataFilters,
                pageIndex: query.PageIndex,
                pageSize: query.PageSize,
                sortOrder: query.SortOrder,
                sortField: query.SortField
            );

            var responses = new List<EntitySubscriptionSettingResponse>();

            if (Records.Count > 0)
            {
                await PrepareResponses(results: Records, responses: responses);
            }

            return QueryRecordsResponse<EntitySubscriptionSettingResponse>.BuildSuccessResponse(
                count: Count,
                records: [.. responses],
                requestUri: securityContext.RequestUri
            );
        }
        catch (Exception ex)
        {
            logger.LogError(exception: ex, message: "{Message}", args: ex.Message);

            throw;
            //return Response
            //    .BuildQueryRecordsResponse<EntitySubscriptionSettingResponse>()
            //    .BuildErrorResponse(
            //        errors: ErrorResponse.BuildExternalError(error: ex.Message),
            //        requestUri: securityContext.RequestUri.ToString()
            //    );
        }
    }

    private async Task PrepareResponses(
        List<EntitySubscriptionSetting> results,
        List<EntitySubscriptionSettingResponse> responses
    )
    {
        //var memberIds = results
        //    .Where(x => x.EntityType == EntityTypeEnum.Member)
        //    .Select(x => x.EntityId)
        //    .ToArray();

        //var (_, Records) =
        //    memberIds.Length != 0
        //        ? await genericRepository.FindAllAsync<Member>(x => memberIds.Contains(x.Id))
        //        : (0, []);

        foreach (var result in results)
        {
            //var member = Records.Find(x => x.Id == result.EntityId);

            var response = new EntitySubscriptionSettingResponse(entitySubscriptionSetting: result);

            //if (member is not null)
            //{
            //    ClassExtensions.MapProperties(
            //        source: new Dictionary<string, object>()
            //        {
            //            { nameof(EntitySubscriptionSettingResponse.Name), member.Name },
            //            { nameof(EntitySubscriptionSettingResponse.EntityId), member.Id },
            //        },
            //        destination: response
            //    );
            //}

            responses.Add(response);
        }
    }

    private static Expression<Func<EntitySubscriptionSetting, bool>> MapDataFilters(
        GetEntitySubscriptionSettingsQuery query
    )
    {
        Expression<Func<EntitySubscriptionSetting, bool>> dataFilters = x =>
            x.SubscriberId == query.SubscriberId && x.EntityType == query.EntityType;

        return dataFilters;
    }

    #endregion
}
