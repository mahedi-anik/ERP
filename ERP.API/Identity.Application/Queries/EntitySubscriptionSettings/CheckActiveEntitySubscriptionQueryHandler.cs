using Base.Application.DTOs.Responses;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using FluentValidation;
using Identity.Application.DTOs.Responses;
using MediatR;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class CheckActiveEntitySubscriptionQueryHandler(
    IValidator<CheckActiveEntitySubscriptionQuery> validator,
    IAuthenticationContextProvider authenticationContextProvider,
    IEntitySubscriptionSettingValidationService entitySubscriptionValidationService
)
    : IRequestHandler<
        CheckActiveEntitySubscriptionQuery,
        QueryRecordsResponse<ActiveEntitySubscriptionResponse>
    >
{
    #region Methods

    public async Task<QueryRecordsResponse<ActiveEntitySubscriptionResponse>> Handle(
        CheckActiveEntitySubscriptionQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = authenticationContextProvider.GetAuthenticationContext();

        //try
        //{
        var validationResult = await validator.ValidateAsync(
            instance: query,
            cancellation: cancellationToken
        );
        validationResult.EnsureValidation();

        var responses = new List<ActiveEntitySubscriptionResponse>();

        var results = await entitySubscriptionValidationService.CheckActiveEntitySubscription(
            entityType: query.EntityType,
            entityIds: query.EntityIds
        );

        responses.AddRange(
            results.Select(x => new ActiveEntitySubscriptionResponse(
                entityId: x.EntityId,
                isPermitted: x.hasPermission
            ))
        );

        return QueryRecordsResponse<ActiveEntitySubscriptionResponse>.BuildSuccessResponse(
            count: responses.Count,
            records: [.. responses],
            requestUri: securityContext.RequestUri.ToString()
        );
        //}
        //catch (Exception ex)
        //{
        //    _logger.LogError(
        //        exception: ex,
        //        message: Base.Shared.Constants.LoggingConstants.ERROR_MESSAGE,
        //        args: ex.Message
        //    );

        //    return Response
        //        .BuildQueryRecordsResponse<ActiveEntitySubscriptionResponse>()
        //        .BuildErrorResponse(
        //            errors: ErrorResponse.BuildExternalError(error: ex.Message),
        //            requestUri: securityContext.RequestUri.ToString()
        //        );
        //}
    }

    #endregion
}
