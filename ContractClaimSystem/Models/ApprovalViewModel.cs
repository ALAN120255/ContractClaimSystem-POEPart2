using System.ComponentModel.DataAnnotations;

namespace ContractClaimSystem.Models
{
    public class ApprovalViewModel
    {
        public int ClaimId { get; set; }

        [StringLength(500, ErrorMessage = "Rejection reason cannot exceed 500 characters")]
        public string RejectionReason { get; set; }
    }
}