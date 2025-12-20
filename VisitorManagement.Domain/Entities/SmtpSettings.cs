using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Domain.Entities
{
    public class SmtpSettings
    {
        public int Id { get; set; }
        public string Smtp { get; set; }
        public int Port { get; set; }
        //public bool EnableSSL { get; set; }
        public string EmailId { get; set; }
        public string Password { get; set; }
    }
}
