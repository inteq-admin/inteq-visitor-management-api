using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.Common;

namespace VisitorManagement.Core.DTOs.Filters
{
    public class VisitorFilterDto : FilterDto
    {
        public string? RecipientEmail { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
