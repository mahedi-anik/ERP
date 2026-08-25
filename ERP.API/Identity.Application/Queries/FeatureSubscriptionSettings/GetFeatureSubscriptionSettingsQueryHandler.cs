using Creolytix.Base.Application.DTOs.Responses;
using Creolytix.Base.Application.Extensions;
using Creolytix.Base.Application.Queries;
using Creolytix.Base.Application.Utilities;
using Creolytix.Base.Domain.Entities.DataFilteringFunctionality;
using Creolytix.Base.Domain.Entities.SubscriptionFunctionality;
using Creolytix.Base.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SeliseBlocks.Genesis.Framework.Infrastructure;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class GetFeatureSubscriptionSettingsQueryHandler(
    ILogger<GetFeatureSubscriptionSettingsQueryHandler> logger,
    IValidator<GetFeatureSubscriptionSettingsQuery> validator,
    ISecurityContextProvider securityContextProvider,
    GenericDetailsPaginatedQueryHandler<FeatureSubscriptionSetting> queryHandler
)
    : IQueryHandler<
        GetFeatureSubscriptionSettingsQuery,
        QueryRecordsResponse<FeatureSubscriptionSetting>
    >
{
    #region Fields

    private readonly BatchLogger<GetFeatureSubscriptionSettingsQueryHandler> _logger = new(
        logger: logger,
        batchSize: 1
    );

    #endregion
    #region Ctor

    #endregion

    #region Methods

    public QueryRecordsResponse<FeatureSubscriptionSetting> Handle(
        GetFeatureSubscriptionSettingsQuery query
    )
    {
        return HandleAsync(query: query).Result;
    }

    public async Task<QueryRecordsResponse<FeatureSubscriptionSetting>> HandleAsync(
        GetFeatureSubscriptionSettingsQuery query
    )
    {
        var securityContext = securityContextProvider.GetSecurityContext();

        try
        {
            var validationResult = await validator.ValidateAsync(instance: query);
            validationResult.EnsureValidResult();

            var dataFilters = MapDataFilters(query: query);

            var result = await queryHandler.HandleAsync(
                query: GenericDetailsPaginatedQuery<FeatureSubscriptionSetting>.Map(
                    dataFilters: dataFilters,
                    pageIndex: query.PageIndex,
                    pageSize: query.PageSize,
                    sortOrder: query.SortOrder,
                    sortFieldName: query.SortFieldName
                )
            );

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                exception: ex,
                message: Base.Shared.Constants.LoggingConstants.ERROR_MESSAGE,
                args: ex.Message
            );
            return Response
                .BuildQueryRecordsResponse<FeatureSubscriptionSetting>()
                .BuildErrorResponse(
                    errors: ErrorResponse.BuildExternalError(error: ex.Message),
                    requestUri: securityContext.RequestUri.ToString()
                );
        }
    }

    private static List<DataFilter<FeatureSubscriptionSetting>> MapDataFilters(
        GetFeatureSubscriptionSettingsQuery query
    )
    {
        var dataFilters = new List<DataFilter<FeatureSubscriptionSetting>>
        {
            DataFilter<FeatureSubscriptionSetting>.Build(
                field: nameof(FeatureSubscriptionSetting.SubscriberId),
                filter: MongoDbFilter.Equal,
                value: query.SubscriberId
            ),
        };

        if (query.FeatureTypes is not null && query.FeatureTypes.Length != 0)
        {
            dataFilters.Add(
                DataFilter<FeatureSubscriptionSetting>.Build(
                    field: nameof(FeatureSubscriptionSetting.FeatureType),
                    filter: MongoDbFilter.In,
                    values: query.FeatureTypes.ToObjectArray()
                )
            );
        }

        return dataFilters;
    }

    #endregion
}
