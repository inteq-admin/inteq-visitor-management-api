using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisitorManagement.Core.DTOs.Request
{
    public class InvitationRequestDto
    {       

        [Required(ErrorMessage = "required StaffID")]
        public string StaffID { get; set; }

        [Required(ErrorMessage = "required CompanyId")]
        public string CompanyId { get; set; }

        [Required(ErrorMessage = "required CompanyName")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "required Tower")]
        public string Tower { get; set; }

        //[Required(ErrorMessage = "Invalid request format. Missing required fields: Remarks")]     
        public string? Remarks { get; set; }

        [Required(ErrorMessage = "Invitations list is required.")]
        [MinLength(1, ErrorMessage = "At least one invitation is required.")]
        public List<InvitationDto> Invitations { get; set; }


    }
}
