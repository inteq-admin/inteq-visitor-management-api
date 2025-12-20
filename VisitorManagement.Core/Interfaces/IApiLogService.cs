using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.Interfaces
{
    public interface IApiLogService
    {
        Task LogInfoAsync(string message, string endpoint, string userId = null, string requestPayload = null);
        Task LogWarningAsync(string message, string endpoint, string userId = null, string requestPayload = null);
        Task LogErrorAsync(string message, string endpoint, string exception, string userId = null, string requestPayload = null);
    }
}
