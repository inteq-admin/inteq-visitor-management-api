using Serilog.Context;

namespace VisitorManagement.Api.Middleware
{
    public class CorrelationIdMiddleware
    {
        private const string HeaderName = "X-Correlation-ID";
        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context)
        {
            // Agar client se ID aayi hai to use karo warna nayi generate karo
            var cid = context.Request.Headers.TryGetValue(HeaderName, out var existing) &&
                      !string.IsNullOrWhiteSpace(existing)
                ? existing.ToString()
                : Guid.NewGuid().ToString();

            // HttpContext.Items me store (controller/service me accessible)
            context.Items["TraceId"] = cid;

            // Response header me inject karo
            context.Response.OnStarting(() =>
            {
                if (!context.Response.Headers.ContainsKey(HeaderName))
                    context.Response.Headers.Add(HeaderName, cid);
                return Task.CompletedTask;
            });

            // Serilog ke context me push karo (agar kabhi future me use karna ho)
            using (LogContext.PushProperty("TraceId", cid))
            {
                await _next(context);
            }
        }

    }
}
