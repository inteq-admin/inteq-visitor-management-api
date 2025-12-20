using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Domain.Entities
{
    public class Invitation
    {
        public Guid Id { get; set; }

        public string RecipientEmail { get; set; }

        public DateOnly? FromDate { get; set; }

        public DateOnly? ToDate { get; set; }

        public string? QRCode { get; set; } // Optional if not used

        public string QRCodeBase64 { get; set; }

        public string Tower { get; set; }

        public string CardNumber { get; set; }

        public string CompanyId { get; set; }

        public string CompanyName { get; set; }

        public bool IsEmailSent { get; set; } = false;

        public DateTime? EmailSentAt { get; set; }

        public string StaffNumber { get; set; }

        public string? Remarks { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
