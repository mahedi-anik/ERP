using Base.Application.Providers.Interfaces;
using Base.Application.Services.Interfaces;
using Base.Application.Utilities;
using Base.Domain.Entities.Identity;
using Base.Application.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Base.Application.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
public class FeatureGuardAttribute(
    IAuthenticationContextProvider authenticationContextProvider,
    IFeatureSubscriptionValidationService featureSubscriptionService,
    IBaseRepository<FeatureEndpointMap> featureEndpointMapRepository
) : Attribute, IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        //skip authorization if action is decorated with [AllowAnonymous] attribute
        var allowAnonymous = context
            .ActionDescriptor.EndpointMetadata.OfType<AuthorizationNotRequiredAttribute>()
            .Any();
        if (allowAnonymous)
            return;

        var authenticationContext = authenticationContextProvider.GetAuthenticationContext();

        // user id can not be blank
        if (authenticationContext.User is null)
        {
            await SetErrorStatusAsync(
                context,
                StatusCodes.Status400BadRequest,
                "User is not logge in."
            );
            return;
        }

        // super admin gets access to everything
        if (authenticationContext.IsSuperAdminUser())
        {
            return;
        }

        var requestUri = context.HttpContext.Request.Path.Value?.Trim('/');

        var featureEndPointMap = await featureEndpointMapRepository.FindAsync(f =>
            f.ResourcePath == requestUri
        );

        if (featureEndPointMap is null)
        {
            //await SetErrorStatusAsync(context, StatusCodes.Status400BadRequest, "No resource found for request uri.");
            return;
        }

        var isPermitted = await featureSubscriptionService.CheckActiveFeatureSubscription(
            featureEndPointMap.FeatureId
        );

        if (isPermitted)
        {
            return;
        }

        await SetErrorStatusAsync(
            context,
            StatusCodes.Status403Forbidden,
            "You do not have permission. Contact Administrator."
        );
    }

    private static async Task SetErrorStatusAsync(
        AuthorizationFilterContext context,
        int statusCode,
        string errorMessage
    )
    {
        context.HttpContext.Response.StatusCode = statusCode;
        context.Result = new StatusCodeResult(statusCode);
        context.HttpContext.Response.ContentType = "text/plain"; // Set the content type to plain text
        await context.HttpContext.Response.WriteAsync(errorMessage); // Write the error message to the response body
    }
}
