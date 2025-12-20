using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.DTOs.Response
{
    public class BulkInvitationResponse
    {
        //public int UploadedCount { get; set; }
        //public List<InvitationStatusDto> Invitations { get; set; } = new();



        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public int UploadedCount { get; set; }
        public List<InvitationStatusDto> Invitations { get; set; } = new();
        public int StatusCode { get; set; }  // ✅ Add this line
    }
}
