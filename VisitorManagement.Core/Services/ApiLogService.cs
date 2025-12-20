using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Domain.Entities;

namespace VisitorManagement.Core.Services
{
    public class ApiLogService : IApiLogService
    {
        private readonly IApiLogRepository _logRepository;

        public ApiLogService(IApiLogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public async Task LogInfoAsync(string message, string endpoint, string staffID, string requestPayload = null)
            => await LogAsync("Info", message, endpoint, null, staffID, requestPayload);

        public async Task LogWarningAsync(string message, string endpoint, string staffID, string requestPayload = null)
            => await LogAsync("Warning", message, endpoint, null, staffID, requestPayload);

        public async Task LogErrorAsync(string message, string endpoint, string exception, string staffID, string requestPayload = null)
            => await LogAsync("Error", message, endpoint, exception, staffID, requestPayload);

        private async Task LogAsync(string logType, string message, string endpoint, string exception, string staffID, string requestPayload)
        {
            try
            {
                var log = new ApiLog
                {
                    LogType = logType,
                    Message = message,
                    Exception = exception,
                    CreatedAt = DateTime.UtcNow,
                    Endpoint = endpoint,
                    RequestPayload = requestPayload,
                    staffID = staffID
                };

                await _logRepository.SaveLogAsync(log);
            }
            catch (Exception ex)
            {
                //throw new Exception("An error occurred while saving log entry.", ex);
                throw;
            }


            
        }
    }
}
