using Microsoft.AspNetCore.Mvc.Filters;

namespace Base.Application.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizationRequiredAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // skip authorization if action is decorated with [AuthorizationNotRequired] attribute
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<AuthorizationNotRequiredAttribute>().Any();
        if (allowAnonymous)
            return;

        // authorization
        //var user = (User?)context.HttpContext.Items["User"];
        //if (user == null)
        //{
        //    // not logged in or role not authorized
        //    context.Result = new JsonResult(new { message = "Unauthorized" }) { StatusCode = StatusCodes.Status401Unauthorized };
        //}
    }
}
