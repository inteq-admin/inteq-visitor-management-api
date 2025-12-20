using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.DTOs.Request
{
    public class InvitationDto
    {
        [Required(ErrorMessage = "Recipient is required.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format.")]
        public string RecipientEmail { get; set; }

        [Required(ErrorMessage = "FromDate is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format. Expected format: YYYY-MM-DD")]
        public DateOnly? FromDate { get; set; }

        
        
        [Required(ErrorMessage = "ToDate is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format. Expected format: YYYY-MM-DD")]
        public DateOnly? ToDate { get; set; }
    }

}
