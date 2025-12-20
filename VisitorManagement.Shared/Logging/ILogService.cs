using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Shared.Logging
{
    public interface ILogService
    {
        Task InfoAsync(string eventName, string message, object data = null);
        Task ErrorAsync(string eventName, string message, Exception ex, object data = null);
    }
}
