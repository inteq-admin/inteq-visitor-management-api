using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace VisitorManagement.Shared.Logging
{
    public class LogService : ILogService
    {
        private static readonly JsonSerializerOptions _compactOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        private static readonly JsonSerializerOptions _prettyOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        // set to 'true' if you want pretty multiline JSON (OPTIONAL)
        private readonly bool _pretty = true;

        public Task InfoAsync(string eventName, string message, object data = null)
        {
            var log = new Dictionary<string, object?>
            {
                ["timestamp"] = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss"), // desired format
                ["level"] = "Information",
                ["event"] = eventName,
                ["message"] = message,
                ["data"] = data
            };

            string json = JsonSerializer.Serialize(log, _pretty ? _prettyOptions : _compactOptions);
            Log.Information(json); // Serilog will write exactly this string (appsettings outputTemplate only writes {Message})
            
            return Task.CompletedTask;
        }

        public Task ErrorAsync(string eventName, string message, Exception ex, object data = null)
        {
            var log = new Dictionary<string, object?>
            {
                ["timestamp"] = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                ["level"] = "Error",
                ["event"] = eventName,
                ["message"] = message,
                ["exception"] = new { type = ex.GetType().FullName, message = ex.Message, stack = ex.StackTrace },
                ["data"] = data
            };

            string json = JsonSerializer.Serialize(log, _pretty ? _prettyOptions : _compactOptions);
            Log.Error(json);
            
            return Task.CompletedTask;
        }
    }
}
