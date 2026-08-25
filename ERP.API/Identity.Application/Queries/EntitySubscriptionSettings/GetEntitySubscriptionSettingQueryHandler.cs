using Base.Application.DTOs.Responses;
using Base.Application.Providers.Interfaces;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Queries.EntitySubscriptionSettings;

public class GetEntitySubscriptionSettingQueryHandler(
    ILogger<GetEntitySubscriptionSettingQueryHandler> logger,
    //HasEntityPermissionValidator<EntitySubscriptionSetting> validator,
    IAuthenticationContextProvider securityContextProvider,
    IGenericRepository genericRepository
)
    : IRequestHandler<
        GetEntitySubscriptionSettingQuery,
        QueryRecordResponse<EntitySubscriptionSetting>
    >
{
    #region Methods

    public async Task<QueryRecordResponse<EntitySubscriptionSetting>> Handle(
        GetEntitySubscriptionSettingQuery query,
        CancellationToken cancellationToken
    )
    {
        var securityContext = securityContextProvider.GetAuthenticationContext();

        //try
        //{

        //var validationResult = await validator.ValidateAsync(instance: query);
        //validationResult.EnsureValidation();

        var result = await genericRepository.FindAsync<EntitySubscriptionSetting>(x =>
            x.Id == query.Id
        );

        return QueryRecordResponse<EntitySubscriptionSetting>.BuildSuccessResponse(
            result: result,
            requestUri: securityContext.RequestUri.ToString()
        );
        //}
        //catch (Exception ex)
        //{
        //    logger.LogError(exception: ex, message: "{Message}", args: ex.Message);

        //    return Response
        //        .BuildQueryRecordResponse<EntitySubscriptionSetting>()
        //        .BuildErrorResponse(
        //            errors: ErrorResponse.BuildExternalError(error: ex.Message),
        //            requestUri: securityContext.RequestUri.ToString()
        //        );
        //}
    }

    #endregion
}
