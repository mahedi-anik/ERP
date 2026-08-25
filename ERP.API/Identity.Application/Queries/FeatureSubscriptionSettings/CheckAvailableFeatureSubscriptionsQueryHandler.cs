using Creolytix.Base.Application.DTOs.Responses;
using Creolytix.Base.Application.Extensions;
using Creolytix.Base.Application.Repositories.Interfaces;
using Creolytix.Base.Application.Utilities;
using Creolytix.Base.Domain.Entities.DataFilteringFunctionality;
using Creolytix.Base.Domain.Entities.OrganizationFunctionality;
using Creolytix.Base.Domain.Entities.RoleFunctionality;
using Creolytix.Base.Domain.Entities.SubscriptionFunctionality;
using Creolytix.Base.Domain.Enums;
using FluentValidation;
using Microsoft.Extensions.Logging;
using SeliseBlocks.Genesis.Framework.Infrastructure;

namespace Creolytix.SubscriptionManagement.Application.Queries.FeatureSubscriptionSettings;

public class CheckAvailableFeatureSubscriptionsQueryHandler(
    ILogger<CheckAvailableFeatureSubscriptionsQueryHandler> logger,
    IValidator<CheckAvailableFeatureSubscriptionsQuery> validator,
    ISecurityContextProvider securityContextProvider,
    IGenericMongoDbRepository mongoDbRepository
) : IQueryHandler<CheckAvailableFeatureSubscriptionsQuery, QueryRecordsResponse<FeatureType>>
{
    #region Fields

    private readonly BatchLogger<CheckAvailableFeatureSubscriptionsQueryHandler> _logger = new(
        logger: logger,
        batchSize: 1
    );

    #endregion

    #region Ctor

    #endregion

    #region Methods

    #region Public

    public QueryRecordsResponse<FeatureType> Handle(CheckAvailableFeatureSubscriptionsQuery query)
    {
        return HandleAsync(query: query).Result;
    }

    public async Task<QueryRecordsResponse<FeatureType>> HandleAsync(
        CheckAvailableFeatureSubscriptionsQuery query
    )
    {
        var securityContext = securityContextProvider.GetSecurityContext();

        try
        {
            var validationResult = await validator.ValidateAsync(instance: query);
            validationResult.EnsureValidResult();

            var responses = await Handle_Holistic(query: query);

            return Response
                .BuildQueryRecordsResponse<FeatureType>()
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
                .BuildQueryRecordsResponse<FeatureType>()
                .BuildErrorResponse(
                    errors: ErrorResponse.BuildExternalError(error: ex.Message),
                    requestUri: securityContext.RequestUri.ToString()
                );
        }
    }

    private async Task<List<FeatureType>> Handle_Holistic(
        CheckAvailableFeatureSubscriptionsQuery query
    )
    {
        var responses = new List<FeatureType>();

        switch (query.SubscriberType)
        {
            case SubscriberType.ORGANIZATION:
                {
                    responses = await Handle_Holistic_Organization(query: query);
                }
                break;
            case SubscriberType.ROLE:
                {
                    responses = await Handle_Holistic_Role(query: query);
                }
                break;
            default:
                break;
        }

        return responses;
    }

    private async Task<List<FeatureType>> Handle_Holistic_Organization(
        CheckAvailableFeatureSubscriptionsQuery query
    )
    {
        var (_, Records) = await mongoDbRepository.GetAll(
            dataFilters:
            [
                DataFilter<FeatureSubscriptionSetting>.Build(where: x =>
                    x.SubscriberId == query.SubscriberId && x.SubscriberType == query.SubscriberType
                ),
            ]
        );

        var organizational_settings = Records;

        var responses = new List<FeatureType>();

        // Allow the product segments, SSO and two-factor auth settings for all organizations
        Handle_Default_Permission_Availability_Organization(responses: responses);

        if (organizational_settings.Count > 0)
        {
            // once some settings are set for the organization, check contextual settings to make available
            Handle_Contextual_Permission_Availability_Organization(
                organizational_settings: organizational_settings,
                responses: responses
            );
        }

        return responses;
    }

    private static void Handle_Default_Permission_Availability_Organization(
        List<FeatureType> responses
    )
    {
        // product segment permissions
        responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_SEE);
        responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_UNDERSTAND);
        responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_ADMINISTRATE);
        responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_ANALYZE);
        responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_CUSTOMIZE);

        // sso and 2fa
        responses.Add(FeatureType.PERMISSION_SINGLE_SIGN_ON);
        responses.Add(FeatureType.PERMISSION_TWO_FACTOR_AUTHENTICATION);
    }

    private static void Handle_Contextual_Permission_Availability_Organization(
        List<FeatureSubscriptionSetting> organizational_settings,
        List<FeatureType> responses
    )
    {
        if (
            organizational_settings.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_PRODUCT_SEGMENTS_SEE
            )
        )
        {
            //submodule
            responses.Add(FeatureType.PERMISSION_INTERESTS_CREATE);
            responses.Add(FeatureType.PERMISSION_TRAVELERS_CREATE);
            responses.Add(FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_CREATE);

            // sharing
            responses.Add(FeatureType.PERMISSION_INTERESTS_SHARING);
            responses.Add(FeatureType.PERMISSION_TRAVELERS_SHARING);
            responses.Add(FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_SHARING);
            responses.Add(FeatureType.PERMISSION_VIEWS_SHARING);
            responses.Add(FeatureType.PERMISSION_ALERTS_SHARING);

            // quota
            responses.Add(FeatureType.PERMISSION_INTERESTS_QUOTA);
            responses.Add(FeatureType.PERMISSION_INTERESTS_USED_IN_ALERTS_QUOTA);

            responses.Add(FeatureType.PERMISSION_DISCUSSIONS_POSTING);
            responses.Add(FeatureType.PERMISSION_EVENTS_POSTING);
        }

        if (
            organizational_settings.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_PRODUCT_SEGMENTS_ADMINISTRATE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_ROLE_MANAGEMENT_DEFAULT);
            responses.Add(FeatureType.PERMISSION_ROLE_MANAGEMENT_CUSTOMIZED);

            responses.Add(FeatureType.PERMISSION_COUNTRY_SUBSCRIPTION_MANAGEMENT_DEFAULT);
            responses.Add(FeatureType.PERMISSION_COUNTRY_SUBSCRIPTION_MANAGEMENT_CUSTOMIZED);

            responses.Add(FeatureType.PERMISSION_USERS_QUOTA);
        }

        if (
            organizational_settings.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_TWO_FACTOR_AUTHENTICATION
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_TWO_FACTOR_AUTHENTICATION_EMAIL);
            responses.Add(FeatureType.PERMISSION_TWO_FACTOR_AUTHENTICATION_SMS);
        }

        if (
            organizational_settings.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_DISCUSSIONS_POSTING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_DISCUSSIONS_POSTING_LOCAL);
            responses.Add(FeatureType.PERMISSION_DISCUSSIONS_POSTING_PUBLIC);
        }

        if (
            organizational_settings.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_EVENTS_POSTING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_EVENTS_POSTING_LOCAL);
            responses.Add(FeatureType.PERMISSION_EVENTS_POSTING_PUBLIC);
        }
    }

    private async Task<List<FeatureType>> Handle_Holistic_Role(
        CheckAvailableFeatureSubscriptionsQuery query
    )
    {
        var responses = new List<FeatureType>();

        var organizational_settings_role = await GetOrganizationalFeatureSubscriptionSettings_Role(
            query: query
        );

        if (organizational_settings_role is not null && organizational_settings_role.Count > 0)
        {
            Handle_Contextual_Permission_Availability_Role(
                responses: responses,
                organizational_settings_role: organizational_settings_role
            );
        }

        return responses;
    }

    private static void Handle_Contextual_Permission_Availability_Role(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        PERMISSION_PRODUCT_SEGMENTS_SEE(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_PRODUCT_SEGMENTS_UNDERSTAND(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_PRODUCT_SEGMENTS_ADMINISTRATE(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_PRODUCT_SEGMENTS_ANALYZE(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );

        PERMISSION_SUBMODULE_SEE(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );

        PERMISSION_INTERESTS_SHARING(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_TRAVELERS_SHARING(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_ASSET_COMM_TEMPLATES_SHARING(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_VIEWS_SHARING(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_ALERTS_SHARING(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_EVENTS_POSTING(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_EVENTS_POSTING_LOCAL(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_EVENTS_POSTING_PUBLIC(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_DISCUSSIONS_POSTING(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_DISCUSSIONS_POSTING_LOCAL(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_DISCUSSIONS_POSTING_PUBLIC(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
        PERMISSION_CONTEXT_LAYERS_CUSTOMIZE(
            responses: responses,
            organizational_settings_role: organizational_settings_role
        );
    }

    private static void PERMISSION_CONTEXT_LAYERS_CUSTOMIZE(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // CONTEXT_LAYERS: if context layer customization is enabled for the organization only then context layer add, edit, delete will be available for the role.
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_CONTEXT_LAYERS_CUSTOMIZE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_CUSTOMIZE);

            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_CREATE);
            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_EDIT);
            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_DELETE);
            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_PUBLISH);
            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_GEODATA);
            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_GEODATA_UPLOAD);
            responses.Add(FeatureType.PERMISSION_CONTEXT_LAYERS_GEODATA_DELETE);
        }
    }

    private static void PERMISSION_DISCUSSIONS_POSTING_PUBLIC(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // if discussion posting public is enabled for organization then allow local & public discussion posting for the role
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_DISCUSSIONS_POSTING_PUBLIC
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_DISCUSSIONS_POSTING_LOCAL);
            responses.Add(FeatureType.PERMISSION_DISCUSSIONS_POSTING_PUBLIC);
        }
    }

    private static void PERMISSION_DISCUSSIONS_POSTING_LOCAL(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // if discussion posting local is enabled for organization then only allow local discussion posting for the role
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_DISCUSSIONS_POSTING_LOCAL
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_DISCUSSIONS_POSTING_LOCAL);
        }
    }

    private static void PERMISSION_DISCUSSIONS_POSTING(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // DISCUSSION: if discussion posting is enabled for organization then allow event posting for the role
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_DISCUSSIONS_POSTING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_DISCUSSIONS_POSTING);
        }
    }

    private static void PERMISSION_EVENTS_POSTING_PUBLIC(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // if event posting public is enabled for organization then allow local & public event posting for the role
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_EVENTS_POSTING_PUBLIC
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_EVENTS_POSTING_LOCAL);
            responses.Add(FeatureType.PERMISSION_EVENTS_POSTING_PUBLIC);
        }
    }

    private static void PERMISSION_EVENTS_POSTING_LOCAL(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // if event posting local is enabled for organization then only allow local posting for the role
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_EVENTS_POSTING_LOCAL
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_EVENTS_POSTING_LOCAL);
        }
    }

    private static void PERMISSION_EVENTS_POSTING(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // EVENTS: if event posting is enabled for organization then allow event posting for the role
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_EVENTS_POSTING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_EVENTS_POSTING);
        }
    }

    private static void PERMISSION_ALERTS_SHARING(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // ALERTS
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_ALERTS_SHARING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_ALERTS_SHARING);
        }
    }

    private static void PERMISSION_VIEWS_SHARING(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // VIEWS
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_VIEWS_SHARING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_VIEWS_SHARING);
        }
    }

    private static void PERMISSION_TRAVELERS_SHARING(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // TRAVELERS
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_TRAVELERS_SHARING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_TRAVELERS_SHARING);
        }
    }

    private static void PERMISSION_INTERESTS_SHARING(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // INTERESTS
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_INTERESTS_SHARING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_INTERESTS_SHARING);
        }
    }

    private static void PERMISSION_ASSET_COMM_TEMPLATES_SHARING(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // ASSET_COMM_TEMPLATES
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_SHARING
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_SHARING);
        }
    }

    private static void PERMISSION_PRODUCT_SEGMENTS_SEE(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_PRODUCT_SEGMENTS_SEE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_SEE);

            // VIEWS
            responses.Add(FeatureType.PERMISSION_VIEWS_CREATE);
            responses.Add(FeatureType.PERMISSION_VIEWS_EDIT);
            responses.Add(FeatureType.PERMISSION_VIEWS_DELETE);
            responses.Add(FeatureType.PERMISSION_VIEWS_EXPORT);

            // ALERTS
            responses.Add(FeatureType.PERMISSION_VIEWS_ALERT_CONVERT);
        }
    }

    private static void PERMISSION_PRODUCT_SEGMENTS_UNDERSTAND(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_PRODUCT_SEGMENTS_UNDERSTAND
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_UNDERSTAND);
        }
    }

    private static void PERMISSION_PRODUCT_SEGMENTS_ANALYZE(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // if analyze segment is enabled for the organization then enabled the analyze segment along with report permissions for the role
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_PRODUCT_SEGMENTS_ANALYZE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_ANALYZE);

            responses.Add(FeatureType.PERMISSION_REPORTS_CREATE);
            responses.Add(FeatureType.PERMISSION_REPORTS_EDIT);
            responses.Add(FeatureType.PERMISSION_REPORTS_DELETE);
            responses.Add(FeatureType.PERMISSION_REPORTS_PUBLISH);
        }
    }

    private static void PERMISSION_PRODUCT_SEGMENTS_ADMINISTRATE(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_PRODUCT_SEGMENTS_ADMINISTRATE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_PRODUCT_SEGMENTS_ADMINISTRATE);
        }
    }

    private static void PERMISSION_SUBMODULE_SEE(
        List<FeatureType> responses,
        List<FeatureSubscriptionSetting> organizational_settings_role
    )
    {
        // INTERESTS
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_INTERESTS_CREATE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_INTERESTS_CREATE);
            responses.Add(FeatureType.PERMISSION_INTERESTS_EDIT);
            responses.Add(FeatureType.PERMISSION_INTERESTS_DELETE);
            responses.Add(FeatureType.PERMISSION_INTERESTS_IMPORT);
            responses.Add(FeatureType.PERMISSION_INTERESTS_EXPORT);
        }

        // TRAVELERS
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_TRAVELERS_CREATE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_TRAVELERS_CREATE);
            responses.Add(FeatureType.PERMISSION_TRAVELERS_EDIT);
            responses.Add(FeatureType.PERMISSION_TRAVELERS_DELETE);
            responses.Add(FeatureType.PERMISSION_TRAVELERS_IMPORT);
            responses.Add(FeatureType.PERMISSION_TRAVELERS_EXPORT);
        }

        // ASSET_COMM_TEMPLATES
        if (
            organizational_settings_role.Exists(x =>
                x.FeatureType == FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_CREATE
            )
        )
        {
            responses.Add(FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_CREATE);
            responses.Add(FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_EDIT);
            responses.Add(FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_DELETE);
            responses.Add(FeatureType.PERMISSION_ASSET_COMM_NOTIFICATIONS);
        }
    }

    private async Task<List<FeatureSubscriptionSetting>?> GetOrganizationalFeatureSubscriptionSettings_Role(
        CheckAvailableFeatureSubscriptionsQuery query
    )
    {
        var role =
            await mongoDbRepository.Get(
                dataFilters: [DataFilter<Role>.Build(where: x => x.ItemId == query.SubscriberId)]
            ) ?? throw new InternalSystemException(s: $"{nameof(Role)} doesn't exist");

        var organizationRoleMap =
            await mongoDbRepository.Get(
                dataFilters:
                [
                    DataFilter<OrganizationRoleMap>.Build(where: x => x.RoleId == role.ItemId),
                ]
            )
            ?? throw new InternalSystemException(
                s: $"{nameof(Role)} doesn't belong to any {nameof(Organization)}."
            );

        var organizationId = organizationRoleMap.OrganizationId;

        var (Count, Records) = await mongoDbRepository.GetAll(
            dataFilters:
            [
                DataFilter<FeatureSubscriptionSetting>.Build(where: x =>
                    x.SubscriberId == organizationId
                    && x.SubscriberType == SubscriberType.ORGANIZATION
                ),
            ]
        );

        var rolesOrganizationalFeatureSubscriptionSettings = Count > 0 ? Records : default;

        return rolesOrganizationalFeatureSubscriptionSettings;
    }

    #endregion

    #endregion
}
