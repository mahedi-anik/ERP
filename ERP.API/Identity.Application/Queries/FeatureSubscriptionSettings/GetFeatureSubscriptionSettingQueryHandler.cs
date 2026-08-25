using Creolytix.Base.Application.DTOs.Responses;
using Creolytix.Base.Application.Queries;
using Creolytix.Base.Application.Utilities;
using Creolytix.Base.Domain.Entities.SubscriptionFunctionality;
using Microsoft.Extensions.Logging;
using SeliseBlocks.Genesis.Framework.Infrastructure;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class GetFeatureSubscriptionSettingQueryHandler(
    GenericDetailQueryHandler<FeatureSubscriptionSetting> queryHandler,
    ILogger<GetFeatureSubscriptionSettingQueryHandler> logger,
    ISecurityContextProvider securityContextProvider
)
    : IQueryHandler<
        GetFeatureSubscriptionSettingQuery,
        QueryRecordResponse<FeatureSubscriptionSetting>
    >
{
    #region Fields

    private readonly BatchLogger<GetFeatureSubscriptionSettingQueryHandler> _logger = new(
        logger: logger,
        batchSize: 1
    );

    #endregion
    #region Ctor

    #endregion

    #region Methods

    public QueryRecordResponse<FeatureSubscriptionSetting> Handle(
        GetFeatureSubscriptionSettingQuery query
    )
    {
        return HandleAsync(query: query).Result;
    }

    public async Task<QueryRecordResponse<FeatureSubscriptionSetting>> HandleAsync(
        GetFeatureSubscriptionSettingQuery query
    )
    {
        var securityContext = securityContextProvider.GetSecurityContext();

        try
        {
            return await queryHandler.HandleAsync(query: GenericDetailQuery.Map(id: query.Id));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                exception: ex,
                message: Base.Shared.Constants.LoggingConstants.ERROR_MESSAGE,
                args: ex.Message
            );

            return Response
                .BuildQueryRecordResponse<FeatureSubscriptionSetting>()
                .BuildErrorResponse(
                    errors: ErrorResponse.BuildExternalError(error: ex.Message),
                    requestUri: securityContext.RequestUri.ToString()
                );
        }
    }

    #endregion
}
