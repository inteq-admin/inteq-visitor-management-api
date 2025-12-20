using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.DTOs.Response
{
    public class InvitationStatusDto
    {
        public string Email { get; set; }
        public bool IsInvitationUploaded { get; set; }
        public bool IsEmailSent { get; set; }
        public string Remarks { get; set; }
    }
}
