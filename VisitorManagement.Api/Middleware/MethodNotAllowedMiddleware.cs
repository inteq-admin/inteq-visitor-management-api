using VisitorManagement.Core.Interfaces;

namespace VisitorManagement.Api.Middleware
{
    public class MethodNotAllowedMiddleware
    {
        private readonly RequestDelegate _next;
     

        public MethodNotAllowedMiddleware(RequestDelegate next)
        {
            _next = next;
            
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            if (context.Response.StatusCode == StatusCodes.Status405MethodNotAllowed)
            {
                var log = new
                {
                    Message = "Invalid HTTP method used.",
                    Method = context.Request.Method,
                    Path = context.Request.Path,
                    Timestamp = DateTime.UtcNow,
                    TraceId = Guid.NewGuid().ToString()
                };

                

                // Reset response body to send custom message
                context.Response.ContentType = "application/json";
                var response = new
                {
                    status = false,
                    message = $"HTTP method {context.Request.Method} is not allowed for this endpoint.",
                    statusCode = 405
                };
                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
