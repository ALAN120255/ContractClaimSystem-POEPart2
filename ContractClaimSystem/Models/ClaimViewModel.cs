using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ContractClaimSystem.Models
{
    public class ClaimViewModel
    {
        [Required(ErrorMessage = "Hours worked is required")]
        [Range(1, 300, ErrorMessage = "Hours worked must be between 1 and 300")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(50, 5000, ErrorMessage = "Hourly rate must be between 50 and 5000")]
        [Display(Name = "Hourly Rate (R)")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Additional Notes")]
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        public string AdditionalNotes { get; set; }

        [Display(Name = "Supporting Document")]
        public IFormFile SupportingDocument { get; set; }
    }
}