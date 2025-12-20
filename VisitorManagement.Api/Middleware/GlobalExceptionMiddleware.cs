using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using System.Net;
using System.Text.Json;
using VisitorManagement.Core.Interfaces;

namespace VisitorManagement.Api.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            string traceId = Guid.NewGuid().ToString();
            int statusCode;
            string message;

            // 🔹 Classify exception type
            switch (ex)
            {
                // 🔹 SQL Exception (Database Connectivity)
                case Microsoft.Data.SqlClient.SqlException sqlEx:
                    if (sqlEx.Message.Contains("Error converting data type", StringComparison.OrdinalIgnoreCase))
                    {
                        statusCode = StatusCodes.Status500InternalServerError;
                        message = "An unexpected error occurred. Please try again later.";
                        
                    }
                    
                    else if (sqlEx.Message.Contains("deadlock", StringComparison.OrdinalIgnoreCase))
                    {
                        statusCode = StatusCodes.Status503ServiceUnavailable;
                        message = "Database deadlock detected. Please try again later.";
                    }
                    else
                    {
                        statusCode = StatusCodes.Status500InternalServerError;
                        message = "Database connection error. Unable to process the request.";
                    }
                    break;


                case UnauthorizedAccessException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    message = "Unauthorized access. Please check your credentials.";
                    break;

                case KeyNotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    message = "The requested resource was not found.";
                    break;

                //case InvalidOperationException:
                //    statusCode = StatusCodes.Status400BadRequest;
                //    message = "Invalid operation. Please check your request.";
                //    break;

                case NotImplementedException:
                    statusCode = StatusCodes.Status501NotImplemented;
                    message = "This API method is not yet implemented.";
                    break;


                case HttpRequestException:
                    statusCode = StatusCodes.Status502BadGateway;
                    message = "A service dependency failed. Please try again later.";
                    break;

                case TimeoutException:
                    statusCode = StatusCodes.Status503ServiceUnavailable;
                    message = "Service is temporarily unavailable due to maintenance. Please try again later.";
                    break;


                case TaskCanceledException:                
                    statusCode = StatusCodes.Status503ServiceUnavailable;
                    message = "Request timeout. The server took too long to respond.";
                    break;




                case DbUpdateException:
                    statusCode = StatusCodes.Status500InternalServerError;
                    message = "Database connection error. Unable to process the request.";
                    break;


                case Exception generalEx when generalEx.Message.Contains("Invitation already exists", StringComparison.OrdinalIgnoreCase):
                    statusCode = StatusCodes.Status409Conflict;
                    message = generalEx.Message;
                    break;



                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    message = "An unexpected error occurred. Please try again later.";
                    break;
            }

            // 🔹 Resolve the scoped IApiLogService safely per request
            try
            {
                var apiLogService = context.RequestServices.GetRequiredService<IApiLogService>();
                await apiLogService.LogErrorAsync(
                    message: $"[{traceId}] {message}",
                    endpoint: context.Request.Path,
                    exception: ex.ToString(),
                    userId: "",
                    requestPayload: ""
                );
            }
            catch (Exception logEx)
            {
                // Log failure to Serilog or default logger
                _logger.LogError(logEx, "Failed to log API error through IApiLogService");
            }

            // 🔹 Log to application log as fallback
            _logger.LogError(ex, "Unhandled exception occurred. TraceId: {TraceId}", traceId);

            // 🔹 Build structured response
            var response = new
            {
                status = false,
                message,
                statusCode
                
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}
