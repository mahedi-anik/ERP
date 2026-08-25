using Base.Application.Services.Interfaces;
using Creolytix.Base.Application.Extensions;
using Creolytix.Base.Application.Providers.Interfaces;
using Creolytix.Base.Application.Repositories.Interfaces;
using Creolytix.Base.Application.Utilities;
using Creolytix.Base.Domain.Entities.DataFilteringFunctionality;
using Creolytix.Base.Domain.Entities.SubscriptionFunctionality;
using Creolytix.Base.Domain.Enums;
using Creolytix.Base.Shared.Constants;
using Selise.Ecap.Entities.PrimaryEntities.Security;
using SeliseBlocks.Genesis.Framework.Infrastructure;

namespace Base.Application.Services;

public class ActiveFeatureSubscriptionValidationService(
    ISecurityContextProvider securityContextProvider,
    IOrganizationalContextProvider organizationalContextProvider,
    IGenericMongoDbRepository mongoDbRepository
) : IActiveFeatureSubscriptionValidationService
{
    #region Methods

    public async Task<bool> CheckActiveFeatureSubscription(
        bool isForAuthor = true,
        params FeatureType[] featureTypes
    )
    {
        var hasPermissionFeatureTypes = await CheckActiveFeatureSubscriptions(
            isForAuthor: isForAuthor,
            featureTypes: featureTypes
        );

        return hasPermissionFeatureTypes.Count > 0
            && hasPermissionFeatureTypes.Exists(x => x.HasPermission);
    }

    public async Task<
        List<(FeatureType FeatureType, bool HasPermission)>
    > CheckActiveFeatureSubscriptions(bool isForAuthor = true, params FeatureType[] featureTypes)
    {
        var securityContext = securityContextProvider.GetSecurityContext();

        if (securityContext.Roles is null || !securityContext.Roles.Any())
            throw new ValidationResultException(s: $"{nameof(User)} has no roles assigned.");

        // get the organization id to check for subscription settings for the user's organization
        var organizationId = await organizationalContextProvider.GetUsersOrganizationId();

        // if super admin, return true for all featureTypes
        if (organizationId.IsNullOrBlank() && securityContext.IsSuperAdminUser())
            return [.. featureTypes.Select(x => (x, true))];

        // the active roles of the user
        var roleNames = securityContext.Roles.ToArray();
        var roleTags = new[] { organizationId, RoleConstants.ROLES_BUILT_IN_TAGS };

        // this is to make sure that no one gets access to any api endpoints without having roles other than the built-in ones
        roleNames = [.. roleNames.Where(x => !RoleConstants.SYSTEM_DEFAULT_ROLES.Contains(x))];

        // get the user roles to check for subscription settings for the user's roles
        var (count, records) = await mongoDbRepository.GetAll(
            dataFilters:
            [
                DataFilter<Role>.Build(
                    field: nameof(Role.RoleName),
                    filter: MongoDbFilter.In,
                    values: [.. roleNames]
                ),
                DataFilter<Role>.Build(
                    field: nameof(Role.Tags),
                    filter: MongoDbFilter.AnyIn,
                    values: [.. roleTags]
                ),
            ],
            fields: [nameof(Role.ItemId)]
        );

        if (count == 0)
            throw new ValidationResultException(
                s: $"{nameof(User)} is not assigned to any {nameof(Role)}."
            );

        var roleIds = records.Select(x => x.ItemId).ToArray();

        var hasPermissionFeatureTypes = new List<(FeatureType FeatureType, bool HasPermission)>();

        foreach (var featureType in featureTypes)
        {
            // check feature according to organization and role context
            var hasPermission_featureType = await CheckFeatureTypePermission(
                featureType: featureType,
                organizationId: organizationId,
                roleIds: roleIds,
                isForAuthor: isForAuthor
            );

            hasPermissionFeatureTypes.Add(new(featureType, hasPermission_featureType));
        }

        return hasPermissionFeatureTypes;
    }

    private async Task<bool> CheckFeatureTypePermission(
        FeatureType featureType,
        string organizationId,
        string[] roleIds,
        bool isForAuthor = true
    )
    {
        var hasPermission = false;

        if (
            IfForAuthorOrUserIsSuperAdmin(isForAuthor: isForAuthor)
            && featureType
                is FeatureType.PERMISSION_INTERESTS_EDIT
                    or FeatureType.PERMISSION_INTERESTS_DELETE
                    or FeatureType.PERMISSION_VIEWS_EDIT
                    or FeatureType.PERMISSION_VIEWS_DELETE
                    or FeatureType.PERMISSION_TRAVELERS_EDIT
                    or FeatureType.PERMISSION_TRAVELERS_DELETE
        )
        {
            hasPermission = true;
        }
        else
        {
            var securityContext = securityContextProvider.GetSecurityContext();

            hasPermission = await CheckOrganizationAndRolePermission(
                featureType: featureType,
                organizationId: organizationId,
                roleIds: roleIds,
                hasPermission: hasPermission,
                securityContext: securityContext
            );
        }

        return hasPermission;
    }

    private bool IfForAuthorOrUserIsSuperAdmin(bool isForAuthor)
    {
        var securityContext = securityContextProvider.GetSecurityContext();

        return isForAuthor || securityContext.IsSuperAdminUser();
    }

    private async Task<bool> CheckOrganizationAndRolePermission(
        FeatureType featureType,
        string organizationId,
        string[] roleIds,
        bool hasPermission,
        SecurityContext securityContext
    )
    {
        switch (featureType)
        {
            // role management & country subscription management settings are organization bound
            case FeatureType.PERMISSION_ROLE_MANAGEMENT_DEFAULT:
            case FeatureType.PERMISSION_ROLE_MANAGEMENT_CUSTOMIZED:
            case FeatureType.PERMISSION_COUNTRY_SUBSCRIPTION_MANAGEMENT_DEFAULT:
            case FeatureType.PERMISSION_COUNTRY_SUBSCRIPTION_MANAGEMENT_CUSTOMIZED:
                {
                    if (securityContext.IsSuperAdminUser())
                    {
                        hasPermission = true;
                    }
                    else
                    {
                        var organization_permission = await CheckOrganizationPermission(
                            featureType: featureType,
                            organizationId: organizationId
                        );
                        hasPermission = organization_permission;
                    }
                }
                break;
            // two faction authentication settings are organization bound
            case FeatureType.PERMISSION_TWO_FACTOR_AUTHENTICATION:
            case FeatureType.PERMISSION_TWO_FACTOR_AUTHENTICATION_EMAIL:
            case FeatureType.PERMISSION_TWO_FACTOR_AUTHENTICATION_SMS:

            // SSO settings is organization bound
            case FeatureType.PERMISSION_SINGLE_SIGN_ON:

            // quota settings are organization bound
            case FeatureType.PERMISSION_INTERESTS_QUOTA:
            case FeatureType.PERMISSION_INTERESTS_USED_IN_ALERTS_QUOTA:
            case FeatureType.PERMISSION_USERS_QUOTA:
                {
                    var organization_permission = await CheckOrganizationPermission(
                        featureType: featureType,
                        organizationId: organizationId
                    );
                    hasPermission = organization_permission;
                }
                break;
            // product segment settings are role bound
            case FeatureType.PERMISSION_PRODUCT_SEGMENTS_SEE:
            case FeatureType.PERMISSION_PRODUCT_SEGMENTS_UNDERSTAND:
            case FeatureType.PERMISSION_PRODUCT_SEGMENTS_ADMINISTRATE:
            case FeatureType.PERMISSION_PRODUCT_SEGMENTS_ANALYZE:

            // interests settings are role bound
            case FeatureType.PERMISSION_INTERESTS_CREATE:
            case FeatureType.PERMISSION_INTERESTS_EDIT:
            case FeatureType.PERMISSION_INTERESTS_IMPORT:
            case FeatureType.PERMISSION_INTERESTS_EXPORT:
            case FeatureType.PERMISSION_INTERESTS_DELETE:
            case FeatureType.PERMISSION_INTERESTS_SHARING:

            // traveler settings are role bound
            case FeatureType.PERMISSION_TRAVELERS_CREATE:
            case FeatureType.PERMISSION_TRAVELERS_EDIT:
            case FeatureType.PERMISSION_TRAVELERS_IMPORT:
            case FeatureType.PERMISSION_TRAVELERS_EXPORT:
            case FeatureType.PERMISSION_TRAVELERS_DELETE:
            case FeatureType.PERMISSION_TRAVELERS_SHARING:

            // asset comm. templates are role bound
            case FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_CREATE:
            case FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_EDIT:
            case FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_DELETE:
            case FeatureType.PERMISSION_ASSET_COMM_TEMPLATES_SHARING:
            case FeatureType.PERMISSION_ASSET_COMM_NOTIFICATIONS:

            // views settings are role bound
            case FeatureType.PERMISSION_VIEWS_SHARING:
            case FeatureType.PERMISSION_VIEWS_CREATE:
            case FeatureType.PERMISSION_VIEWS_EDIT:
            case FeatureType.PERMISSION_VIEWS_EXPORT:
            case FeatureType.PERMISSION_VIEWS_DELETE:

            case FeatureType.PERMISSION_VIEWS_ALERT_CONVERT:

            // alert convert settings are role bound
            case FeatureType.PERMISSION_ALERTS_SHARING:

            // event posting settings are role bound
            case FeatureType.PERMISSION_EVENTS_POSTING:
            case FeatureType.PERMISSION_EVENTS_POSTING_LOCAL:
            case FeatureType.PERMISSION_EVENTS_POSTING_PUBLIC:

            // discussions posting settings are role bound
            case FeatureType.PERMISSION_DISCUSSIONS_POSTING:
            case FeatureType.PERMISSION_DISCUSSIONS_POSTING_LOCAL:
            case FeatureType.PERMISSION_DISCUSSIONS_POSTING_PUBLIC:

            // context layer settings are role bound
            case FeatureType.PERMISSION_CONTEXT_LAYERS_CUSTOMIZE:
            case FeatureType.PERMISSION_CONTEXT_LAYERS_CREATE:
            case FeatureType.PERMISSION_CONTEXT_LAYERS_EDIT:
            case FeatureType.PERMISSION_CONTEXT_LAYERS_DELETE:
            case FeatureType.PERMISSION_CONTEXT_LAYERS_PUBLISH:
            case FeatureType.PERMISSION_CONTEXT_LAYERS_GEODATA:
            case FeatureType.PERMISSION_CONTEXT_LAYERS_GEODATA_UPLOAD:
            case FeatureType.PERMISSION_CONTEXT_LAYERS_GEODATA_DELETE:

            // report permissions are role bound
            case FeatureType.PERMISSION_REPORTS_CREATE:
            case FeatureType.PERMISSION_REPORTS_EDIT:
            case FeatureType.PERMISSION_REPORTS_DELETE:
            case FeatureType.PERMISSION_REPORTS_PUBLISH:
                {
                    if (securityContext.IsSuperAdminUser())
                    {
                        hasPermission = true;
                    }
                    else
                    {
                        var role_permission = await CheckRolePermission(
                            featureType: featureType,
                            roleIds: roleIds
                        );
                        hasPermission = role_permission;
                    }
                }
                break;
            default:
                break;
        }

        return hasPermission;
    }

    private async Task<bool> CheckRolePermission(FeatureType featureType, string[] roleIds)
    {
        return await mongoDbRepository.Exists(
            dataFilters:
            [
                DataFilter<FeatureSubscriptionSetting>.Build(
                    field: nameof(FeatureSubscriptionSetting.SubscriberId),
                    filter: MongoDbFilter.In,
                    values: [.. roleIds]
                ),
                DataFilter<FeatureSubscriptionSetting>.Build(where: x =>
                    x.FeatureType == featureType && x.SubscriberType == SubscriberType.ROLE
                ),
            ]
        );
    }

    private async Task<bool> CheckOrganizationPermission(
        FeatureType featureType,
        string organizationId
    )
    {
        return await mongoDbRepository.Exists(
            dataFilters:
            [
                DataFilter<FeatureSubscriptionSetting>.Build(where: x =>
                    x.SubscriberId == organizationId
                    && x.FeatureType == featureType
                    && x.SubscriberType == SubscriberType.ORGANIZATION
                ),
            ]
        );
    }

    #endregion
}
