using System.Diagnostics;
using System.Text;
using System.Text.Json;
using VisitorManagement.Shared.Logging;
using VisitorManagement.Shared.Utilities;

namespace VisitorManagement.Api.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private const int MaxBodyLengthToLog = 2048;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ILogService logService)
        {
            var traceId = Guid.NewGuid().ToString();
            var stopwatch = Stopwatch.StartNew();

            string requestBody = "";
            object parsedRequestBody = null;

            try
            {
                // ✅ Enable buffering so body can be read multiple times
                context.Request.EnableBuffering();

                // ✅ Handle Form-data or x-www-form-urlencoded
                if (context.Request.HasFormContentType)
                {
                    var form = await context.Request.ReadFormAsync();
                    parsedRequestBody = form.ToDictionary(f => f.Key, f => f.Value.ToString());
                }
                else if (context.Request.Body != null)
                {
                    using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                    requestBody = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;

                    if (requestBody.Length > MaxBodyLengthToLog)
                        requestBody = requestBody[..MaxBodyLengthToLog] + "...(truncated)";

                    // ✅ Try to parse JSON
                    if (!string.IsNullOrWhiteSpace(requestBody))
                    {
                        if (context.Request.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) == true)
                        {
                            try
                            {
                                parsedRequestBody = JsonSerializer.Deserialize<object>(requestBody);
                            }
                            catch
                            {
                                parsedRequestBody = MaskingHelper.MaskPayload(requestBody);
                            }
                        }
                        else
                        {
                            parsedRequestBody = requestBody;
                        }
                    }
                }
            }
            catch
            {
                parsedRequestBody = "[unreadable request body]";
            }

            // ✅ Log request start
            await logService.InfoAsync("RequestStarted", "Request received", new
            {
                TraceId = traceId,
                HttpMethod = context.Request.Method,
                RequestPath = context.Request.Path,
                ContentType = context.Request.ContentType,
                ContentLength = context.Request.ContentLength,
                RequestBody = parsedRequestBody
            });

            // ✅ Capture response
            var originalBodyStream = context.Response.Body;
            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            try
            {
                await _next(context);

                stopwatch.Stop();
                memoryStream.Seek(0, SeekOrigin.Begin);
                var responseText = await new StreamReader(memoryStream).ReadToEndAsync();

                if (responseText.Length > MaxBodyLengthToLog)
                    responseText = responseText[..MaxBodyLengthToLog] + "...(truncated)";

                object parsedResponseBody;
                try
                {
                    parsedResponseBody = JsonSerializer.Deserialize<object>(responseText);
                }
                catch
                {
                    parsedResponseBody = MaskingHelper.MaskPayload(responseText);
                }

                // ✅ Log response
                await logService.InfoAsync("RequestCompleted", "Request finished", new
                {
                    TraceId = traceId,
                    StatusCode = context.Response.StatusCode,
                    ExecutionTimeMs = stopwatch.ElapsedMilliseconds,
                    ResponseBody = parsedResponseBody
                });

                memoryStream.Seek(0, SeekOrigin.Begin);
                await memoryStream.CopyToAsync(originalBodyStream);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                // ✅ Log exception
                await logService.ErrorAsync("RequestFailed", "Unhandled exception", ex, new
                {
                    TraceId = traceId,
                    ExecutionTimeMs = stopwatch.ElapsedMilliseconds,
                    ExceptionMessage = ex.Message,
                    ExceptionType = ex.GetType().FullName
                });

                throw;
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }
    }
}
