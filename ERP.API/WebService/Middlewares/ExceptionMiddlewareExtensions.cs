namespace WebService.Middlewares;


public static class ExceptionMiddlewareExtensions
{
    /*
     public static void ConfigureExceptionHandler(this IApplicationBuilder app)
     {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    context.Response.ContentType = "application/json";
                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature != null)
                    {
                        //var logger = context.RequestServices.GetRequiredService<ILoggerManager>();
                        //logger.LogError(contextFeature.Error.Message, contextFeature.Error);

                        var isHandledException = contextFeature.Error.GetType().Equals(typeof(HandledException));
                        ErrorDetails errorDetails = null;
                        if (isHandledException)
                        {
                            errorDetails = new ErrorDetails()
                            {
                                StatusCode = (int)HttpStatusCode.BadRequest,
                                Message = contextFeature.Error.Message
                            };
                        }
                        else
                        {
                            errorDetails = new ErrorDetails()
                            {
                                StatusCode = context.Response.StatusCode,
                                Trace = JsonConvert.SerializeObject(contextFeature.Error),
                                IsUnhandled = true
                            };
                        }

                        await context.Response.WriteAsync(errorDetails.ToString());
                    }
                });
            });
        }*/
}
