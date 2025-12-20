using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Domain.Entities
{
    public class ApiLog
    {
        public int Id { get; set; }

        public string LogType { get; set; }  // Info, Warning, Error

        public string Message { get; set; }

        public string? Exception { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Endpoint { get; set; }

        public string? RequestPayload { get; set; }

        public string staffID { get; set; }
    }
}
