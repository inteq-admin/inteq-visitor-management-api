using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace VisitorManagement.Api.Swagger
{
    public class AddUnauthorizedResponseOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Unauthorized - Token missing or invalid" });
            operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Forbidden - You don’t have permission" });
        }
    }
}
