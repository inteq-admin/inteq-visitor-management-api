using System.Text.Json;

namespace VisitorManagement.Api.Middleware
{
    public class DuplicateKeyValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<DuplicateKeyValidationMiddleware> _logger;

        public DuplicateKeyValidationMiddleware(RequestDelegate next, ILogger<DuplicateKeyValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.ContentType != null &&
                context.Request.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                // ✅ Allow body to be read multiple times
                context.Request.EnableBuffering();

                // ✅ Copy the request body to a memory stream (DON’T dispose original)
                string body;
                using (var ms = new MemoryStream())
                {
                    await context.Request.Body.CopyToAsync(ms);
                    body = System.Text.Encoding.UTF8.GetString(ms.ToArray());
                    ms.Position = 0;
                }

                // ✅ Reset request body position for next middleware (very important)
                context.Request.Body.Position = 0;

                try
                {
                    using var doc = JsonDocument.Parse(body, new JsonDocumentOptions
                    {
                        CommentHandling = JsonCommentHandling.Skip,
                        AllowTrailingCommas = true
                    });

                    var duplicates = FindDuplicateKeys(doc.RootElement);

                    if (duplicates.Any())
                    {
                        var message = $"Duplicate fields found: {string.Join(", ", duplicates)}";

                        // 🔹 Optional: log duplicate keys
                        _logger.LogWarning("Duplicate JSON keys detected: {Duplicates}", string.Join(", ", duplicates));

                        context.Response.StatusCode = StatusCodes.Status400BadRequest;
                        await context.Response.WriteAsJsonAsync(new
                        {
                            status = false,
                            message,
                            statusCode = 400
                        });
                        return;
                    }
                }
                catch (JsonException)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        status = false,
                        message = "Invalid JSON format.",
                        statusCode = 400
                    });
                    return;
                }
            }

            // ✅ Continue normal pipeline
            await _next(context);
        }

        private static List<string> FindDuplicateKeys(JsonElement element)
        {
            var duplicates = new List<string>();

            if (element.ValueKind == JsonValueKind.Object)
            {
                var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var property in element.EnumerateObject())
                {
                    if (!keys.Add(property.Name))
                    {
                        duplicates.Add(property.Name);
                    }
                    duplicates.AddRange(FindDuplicateKeys(property.Value));
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                    duplicates.AddRange(FindDuplicateKeys(item));
            }

            return duplicates;
        }
    }
}
