using System.Security.Claims;
using Base.Application.Extensions;
using Base.Application.Repositories.Interfaces;
using Base.Domain.Entities.Identity;
using Identity.Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Newtonsoft.Json;

namespace Identity.Application.Middlewares;

public class JwtMiddleware(RequestDelegate next)
{
    //private readonly IUserRepository _userRepository;
    private static readonly JsonSerializer jsonSerializer = new JsonSerializer();

    public async Task Invoke(
        HttpContext httpContext,
        //IRoleRepository roleRepository,
        //IClaimPermissionRepository claimPermissionRepository,
        IGenericRepository genericRepository,
        ITokenGeneratorService jwtService
    )
    {
        try
        {
            var token = httpContext
                .Request.Headers["Authorization"]
                .FirstOrDefault()
                ?.Split(" ")
                .Last();
            var requestUri = httpContext.Request.Path.Value;

            httpContext.Items["AccessToken"] = token;
            httpContext.Items["RequestUri"] = requestUri;

            //if (!token.IsNullOrBlank())
            //{
            if (httpContext?.User.Identity is not ClaimsIdentity identity)
                return;

            var userClaims = new[] { "/authenticatetoken", "/validatetoken" };
            var (isValid, userId) = jwtService.ValidateJwtToken(token);
            if (isValid)
            {
                if (!userId.IsNullOrBlank())
                {
                    // attach user to context on successful jwt validation

                    // Decide whether to include Member or not
                    Func<IQueryable<AppUser>, IIncludableQueryable<AppUser, object>> includes =
                        query => query.Include(r => r.UserRoles);

                    var user = await genericRepository.FindAsync(userId, includes);

                    if (user is not null)
                    {
                        // TODO: do role based authentication later

                        //var roleMaps = await roleRepository.GetUserRoles(userId);
                        //var roleIds = roleMaps.Select(r => r.RoleId).ToArray();
                        //var claimMaps = await claimPermissionRepository.GetClaimsForRoleIds(roleIds);
                        //var claims = await claimPermissionRepository.GetClaimsForClaimNames(claimMaps.Select(x => x.ClaimPermission).ToArray());

                        //var requestUris = claims.Select(x => x.RequestUri.ToLower()).ToArray();

                        //if (requestUris.Contains(requestUri.ToLower().Trim('/')))
                        //{
                        httpContext.Items["User"] = user;
                        //}
                    }
                }
            }
            //}

            if (!isValid && !userClaims.Any(x => requestUri.ToLower().EndsWith(x)))
            {
                httpContext.Response.StatusCode = 401;
                await httpContext.Response.WriteAsync("Unauthorized");
            }
            else
            {
                //if (userClaims.Contains(requestUri))
                //{
                // Call the next delegate/middleware in the pipeline.
                await next(httpContext);
            }
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var logMessage =
            $"Unhandled exception thrown on request Trace: [{context.TraceIdentifier}] Method: [{context.Request.Method}] {context.Request.GetDisplayUrl()} : {exception.Message}.";

        //logger.LogError(exception, "{Message}", logMessage);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        //using (var writer = new HttpResponseStreamWriter(context.Response.Body, Encoding.UTF8))
        //{
        //    //switch (errorVerbosity)
        //    //{
        //    //    case ErrorVerbosities.None:
        //    //        jsonSerializer.Serialize(writer, BasicErrorMessage);
        //    //        break;

        //    //    case ErrorVerbosities.ExceptionMessage:
        //    //        jsonSerializer.Serialize(writer, exception.Message);
        //    //        break;

        //    //    case ErrorVerbosities.StackTrace:
        //    jsonSerializer.Serialize(writer, exception);
        //    //        break;
        //    //}

        //    await writer.FlushAsync();
        //}
        await context.Response.WriteAsync(JsonConvert.SerializeObject(exception));
    }
}
