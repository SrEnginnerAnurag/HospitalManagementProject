using System.Net;
using System.Text.Json;
using HospitalApplicationAPIProject.GlobalExceptionHandlingFolder.ExceptionFolder;
using Microsoft.AspNetCore.Http.HttpResults;
namespace HospitalApplicationAPIProject.GlobalExceptionHandlingFolder.ExtensionFolder
{
    public class ExceptionHandler
    { 
        //  ye ek custom global exception handler middleware likha hai — jo .NET Web API mein error ko gracefully handle karne ke liye use hota hai. 
        
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandler> _logger;
        public ExceptionHandler(RequestDelegate next, ILogger<ExceptionHandler> logger)
        {
            _next = next;   
           _logger = logger;
        }

        /*
          Yeh hota hai main method har middleware ka.

          await _next(httpContext); likhte ho → iska matlab agle middleware ko call karo.

          Agar exception aata hai, to catch (Exception ex) block execute hota hai.

          Us exception ko handle karne ke liye HandleException() call hoti hai.
        */
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                _logger.LogInformation("request forword successfully");
                await _next(httpContext);

                // Check if the response status code is 401 Unauthorized  , yaha per hm by default hm custom string likhte hai.
                if (httpContext.Response.StatusCode == StatusCodes.Status401Unauthorized || httpContext.Response.StatusCode == StatusCodes.Status403Forbidden)
                {
                    // Clear the default response
                    httpContext.Response.Clear();
                    httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                    httpContext.Response.ContentType = "application/json";

                    var response = new
                    {
                        message = "Permission Denied"
                    };

                    await httpContext.Response.WriteAsync(JsonSerializer.Serialize(response));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("there is error please check your code");
                await HandleException(httpContext, ex);
            }

        }

        //Yeh method error ke type ke according response deta hai:  
        private Task HandleException(HttpContext httpContext, Exception ex)
        {
            var statusCode = ex switch
            {
                ArgumentNullException => HttpStatusCode.BadRequest,
                ArgumentException => HttpStatusCode.BadRequest,
                UnauthorizedAccessException => HttpStatusCode.Unauthorized,
                NotImplementedException => HttpStatusCode.NotImplemented,
                KeyNotFoundException => HttpStatusCode.NotFound,
                _ => HttpStatusCode.InternalServerError
            };

            var response = new
            {
                StatusCode = statusCode,
                Message = ex.Message,   // 🔥 Directly return the message you wrote in throw new Exception("...")
                isSuccess = false
            };

            var payload = JsonSerializer.Serialize(response);

            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)statusCode;

            return httpContext.Response.WriteAsync(payload);

        }


    }
}
