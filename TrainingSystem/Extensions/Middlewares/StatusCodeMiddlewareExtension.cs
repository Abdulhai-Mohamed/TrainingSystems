using Entities.ErroModel;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace TrainingSystem.Extensions.Middlewares
{
    public static class StatusCodeMiddlewareExtension
    {
        private static string GetErrorMessage(HttpContext httpContext)
        {
            // Check if the CustomAuthorizationFailure header exists
            if (httpContext.Response.Headers.TryGetValue("CustomAuthorizationFailure", out var headerValues))
            {
                return headerValues.FirstOrDefault();
            }

            // If the header doesn't exist, return a fixed message
            return "Default error message";
        }

        public static void ConfigureStatusCodeHandling(
            this IApplicationBuilder app
        )
        {
            app.UseStatusCodePages(async StatusCodeContext =>
            {
                // Set the response as JSON
                StatusCodeContext.HttpContext.Response.ContentType = "application/json";

                // Check if it's a 401 Unauthorized
                if (StatusCodeContext.HttpContext.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
                {
                    var errorMessage = GetErrorMessage(StatusCodeContext.HttpContext);
                    var message = errorMessage is not null ? errorMessage : "Check your token ya nerm";

                    await StatusCodeContext.HttpContext.Response.WriteAsync(
                        new ErrorDetails
                        {
                            StatusCode = StatusCodes.Status401Unauthorized,
                            Message = message
                        }.ToString()
                    );
                }
                // Check if it's a 403 Forbidden
                else if (StatusCodeContext.HttpContext.Response.StatusCode == (int)HttpStatusCode.Forbidden)
                {
                    var errorMessage = GetErrorMessage(StatusCodeContext.HttpContext);
                    var message = errorMessage is not null ? errorMessage : "الناس مقامات ياصحبي Check your roles and claims ya user ya normal";

                    await StatusCodeContext.HttpContext.Response.WriteAsync(
                       new ErrorDetails
                       {
                           StatusCode = StatusCodes.Status403Forbidden,
                           Message = message
                       }.ToString()
                   );
                }
            });
        }
    }
}