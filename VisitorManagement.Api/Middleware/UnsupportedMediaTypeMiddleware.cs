using System.Net;
using System.Text.Json;

namespace VisitorManagement.Api.Middleware
{
    public class UnsupportedMediaTypeMiddleware
    {
        private readonly RequestDelegate _next;

        public UnsupportedMediaTypeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Only check if request has body (POST/PUT/PATCH)
            if (context.Request.Method == HttpMethods.Post ||
                context.Request.Method == HttpMethods.Put ||
                context.Request.Method == HttpMethods.Patch)
            {
                // Check if Content-Type is valid JSON
                if (string.IsNullOrWhiteSpace(context.Request.ContentType) ||
                    !context.Request.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = (int)HttpStatusCode.UnsupportedMediaType;
                    context.Response.ContentType = "application/json";

                    var result = JsonSerializer.Serialize(new
                    {
                        status = false,
                        message = "Unsupported media type. Please use Content-Type: application/json",
                        statusCode = 415
                    });

                    await context.Response.WriteAsync(result);
                    return;
                }
            }

            await _next(context);
        }
    }
}
