using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string to, string subjectFallback, string qrBase64, string qrImagePath, Dictionary<string, string> placeholders = null);
    }
}
