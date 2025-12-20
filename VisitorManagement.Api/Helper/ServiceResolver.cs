using VisitorManagement.Core.Interfaces;

namespace VisitorManagement.Api.Helper
{
    public static class ServiceResolver
    {
        public static IApiLogService GetApiLogService(HttpContext context)
        {
            return context.RequestServices.GetRequiredService<IApiLogService>();
        }
    }
}
