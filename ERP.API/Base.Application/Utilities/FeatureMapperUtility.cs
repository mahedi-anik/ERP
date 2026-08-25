using Base.Domain.Entities.Base;
using Base.Domain.Entities.Identity;
using Base.Domain.Enums;
using Base.Shared.Constants;

namespace Base.Application.Utilities;

public static class FeatureMapperUtility
{
    private static readonly Dictionary<Type, string> FeatureMappings = new()
    {
        { typeof(Organization), FeatureConstants.Feature_UserManagement_Organization },
        { typeof(AppUser), FeatureConstants.Feature_UserManagement_User },
        { typeof(AppRole), FeatureConstants.Feature_UserManagement_Role },
    };

    public static string? GetEntityTypeFeatureId<TEntity>(string? action)
        where TEntity : EntityBase
    {
        if (FeatureMappings.TryGetValue(typeof(TEntity), out var featureName))
        {
            if (Enum.TryParse(action, out ModuleActionEnum moduleAction))
            {
                return $"{featureName}/{moduleAction}";
            }
            return $"{featureName}/{action}";
        }

        return null;
    }
}
