using Creolytix.Base.Application.DTOs.Responses;
using Creolytix.Base.Application.Extensions;
using Creolytix.Base.Application.Services.Interfaces;
using Creolytix.Base.Application.Utilities;
using Creolytix.SubscriptionManagement.Application.DTOs.Responses;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SeliseBlocks.Genesis.Framework.Infrastructure;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class CheckActiveFeatureSubscriptionQueryHandler(
    ILogger<CheckActiveFeatureSubscriptionQueryHandler> logger,
    IValidator<CheckActiveFeatureSubscriptionQuery> validator,
    ISecurityContextProvider securityContextProvider,
    IActiveFeatureSubscriptionValidationService validationService
)
    : IQueryHandler<
        CheckActiveFeatureSubscriptionQuery,
        QueryRecordsResponse<ActiveFeatureSubscriptionResponse>
    >
{
    #region Fields

    private readonly BatchLogger<CheckActiveFeatureSubscriptionQueryHandler> _logger = new(
        logger: logger,
        batchSize: 1
    );

    #endregion

    #region Methods

    public QueryRecordsResponse<ActiveFeatureSubscriptionResponse> Handle(
        CheckActiveFeatureSubscriptionQuery query
    )
    {
        return HandleAsync(query: query).Result;
    }

    public async Task<QueryRecordsResponse<ActiveFeatureSubscriptionResponse>> HandleAsync(
        CheckActiveFeatureSubscriptionQuery query
    )
    {
        var securityContext = securityContextProvider.GetSecurityContext();

        try
        {
            var validationResult = await validator.ValidateAsync(instance: query);
            validationResult.EnsureValidResult();

            var responses = new List<ActiveFeatureSubscriptionResponse>();

            var hasPermissions = await validationService.CheckActiveFeatureSubscriptions(
                featureTypes: query.FeatureTypes,
                isForAuthor: false
            );

            responses.AddRange(
                hasPermissions.Select(x => new ActiveFeatureSubscriptionResponse(
                    featureType: x.FeatureType,
                    isPermitted: x.HasPermission
                ))
            );

            return Response
                .BuildQueryRecordsResponse<ActiveFeatureSubscriptionResponse>()
                .BuildSuccessResponse(
                    count: responses.Count,
                    records: responses,
                    requestUri: securityContext.RequestUri.ToString()
                );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                exception: ex,
                message: Base.Shared.Constants.LoggingConstants.ERROR_MESSAGE,
                args: ex.Message
            );
            return Response
                .BuildQueryRecordsResponse<ActiveFeatureSubscriptionResponse>()
                .BuildErrorResponse(
                    errors: ErrorResponse.BuildExternalError(error: ex.Message),
                    requestUri: securityContext.RequestUri.ToString()
                );
        }
    }

    #endregion
}
