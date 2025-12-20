using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.DTOs.Request
{
    public class ResendInvitationRequestDto
    {
        //public string RecipientEmail { get; set; }
        //public DateOnly FromDate { get; set; }
        //public DateOnly ToDate { get; set; }
        //public string staffID { get; set; }
        //public string CompanyId { get; set; }
        //public string CompanyName { get; set; }
        //public string Tower { get; set; }
        //public string Remarks { get; set; }




        [Required(ErrorMessage = "required StaffID")]
        public string staffID { get; set; }

        [Required(ErrorMessage = "required CompanyId")]
        public string CompanyId { get; set; }

        [Required(ErrorMessage = "required CompanyName")]
        public string CompanyName { get; set; }


        [Required(ErrorMessage = "required Tower")]
        public string Tower { get; set; }

        public string? Remarks { get; set; }

        [Required(ErrorMessage = "Recipient is required.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format.")]
        public string RecipientEmail { get; set; }

        [Required(ErrorMessage = "required FromDate")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format. Expected format: YYYY-MM-DD")]
        public DateOnly? FromDate { get; set; }

        [Required(ErrorMessage = "required ToDate")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format. Expected format: YYYY-MM-DD")]
        public DateOnly? ToDate { get; set; }

        

       

        


        
       
    }

}
