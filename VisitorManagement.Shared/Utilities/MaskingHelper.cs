using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Shared.Utilities
{
    public static class MaskingHelper
    {
        public static string MaskEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return email;
            var parts = email.Split('@');
            if (parts.Length != 2) return email;
            var name = parts[0];
            if (name.Length <= 2) return "***@" + parts[1];
            return $"{name[0]}***{name[^1]}@{parts[1]}";
        }

        public static object MaskPayload(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload)) return payload;
            // Try to parse JSON and mask common fields
            try
            {
                var doc = System.Text.Json.JsonDocument.Parse(payload);
                var root = doc.RootElement;

                if (root.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (var prop in root.EnumerateObject())
                    {
                        var name = prop.Name.ToLowerInvariant();
                        if (name.Contains("email"))
                            dict[prop.Name] = MaskEmail(prop.Value.GetString());
                        else if (name.Contains("password") || name.Contains("pwd"))
                            dict[prop.Name] = "****";
                        else
                            dict[prop.Name] = prop.Value.ValueKind == System.Text.Json.JsonValueKind.String ? prop.Value.GetString() : prop.Value.ToString();
                    }
                    return dict;
                }
            }
            catch { /* not JSON or parse failed */ }

            // fallback: truncate if long
            return payload.Length > 200 ? payload.Substring(0, 200) + "...(truncated)" : payload;
        }
    }

}
