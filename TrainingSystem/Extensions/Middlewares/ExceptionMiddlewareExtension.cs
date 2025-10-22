using Entities.ErroModel;
using Microsoft.AspNetCore.Diagnostics;
using System.Net;

namespace TrainingSystem.Extensions
{
    public static class ExceptionMiddlewareExtension
    {
        public static void ConfigureExceptionHandling(
            this IApplicationBuilder app,
            NLog.Logger logger
        )
        {
            //Global exception handling:
            // Adds a middleware to the pipeline that will catch exceptions, log them, and re-execute the request in an alternate pipeline.
            // The request will not be re-executed if the response has already started.

            //app.UseExceptionHandler("/Error");//redirect the request to error controller
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async HttpContext =>
                {
                    //1-set the status code to 500
                    HttpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    //2-set the response as json not any other types like xml or text
                    HttpContext.Response.ContentType = "application/json";

                    //3-
                    //Gets the collection of HTTP features provided by the server and middleware available on this request,
                    //then Retrieves the requested feature from the collection,
                    //here we waant retreive IExceptionHandlerFeature which represent all the errors in the requesst
                    var contextExceptionFeature = HttpContext
                        .Features
                        .Get<IExceptionHandlerFeature>();
                    if (contextExceptionFeature != null)
                    {
                        Exception ex = contextExceptionFeature.Error;

                        if (ex is NullReferenceException || ex is ArgumentNullException)
                        {
                            logger.Error($"from gloal exception handling for Nulls\n an error occured:\n{ex}");
                            // Handle NullReferenceException differently
                            await HttpContext.Response.WriteAsync(
                                         new ErrorDetails
                                         {
                                             StatusCode = HttpContext.Response.StatusCode,
                                             Message = ex.Message
                                         }.ToString()
                                     );
                        }
                        else
                        {
                            // Handle other exceptions
                            logger.Error($"from gloal exception handling\n an error occured:\n{ex}"
                                                   );
                            await HttpContext.Response.WriteAsync(
                                new ErrorDetails
                                {
                                    StatusCode = HttpContext.Response.StatusCode,
                                    Message = "INTERNAL SERVER ERROR YA MO7TARM"
                                }.ToString()
                            );
                        }
                    }
                });
            });
        }
    }
}

//exceptions are many, beside the modelstate validation  errors>> it is bad idea to return fixed message to the end user
//although it is useful to hide  exception from end user and log it internaly to us as developers
//but still at least the end user need to see the ModelState validation errors, and this can't happen here
//because our global exception handling not reach or check the modelstate validation error, our handler
//work only when exception raise, modelstate raise null exception when no obj passed in body
//but null excepton not usful to end user, so to let him see modelstate errors we need either to return it manully
//in each action or use our ValidationFilterAttribute action filter before each action