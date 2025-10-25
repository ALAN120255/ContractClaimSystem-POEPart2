using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractClaimSystem.Models
{
    public enum ClaimStatus
    {
        Pending,
        Approved,
        Rejected
    }

    [Table("Claims")]
    public class Claim
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Lecturer ID is required")]
        [StringLength(50)]
        [Column("LecturerId")]
        public string LecturerId { get; set; }

        [Required(ErrorMessage = "Lecturer name is required")]
        [StringLength(200)]
        [Column("LecturerName")]
        public string LecturerName { get; set; }

        [Required(ErrorMessage = "Hours worked is required")]
        [Range(0.1, 300, ErrorMessage = "Hours worked must be between 0.1 and 300")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(50, 10000, ErrorMessage = "Hourly rate must be between 50 and 10000")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal HourlyRate { get; set; }

        [StringLength(1000)]
        [Column("AdditionalNotes")]
        public string AdditionalNotes { get; set; }

        [Required]
        [Column("Status")]
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        [Required]
        [Column("SubmittedDate")]
        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        [Column("ProcessedDate")]
        public DateTime? ProcessedDate { get; set; }

        [StringLength(200)]
        [Column("ProcessedBy")]
        public string ProcessedBy { get; set; }

        [StringLength(1000)]
        [Column("RejectionReason")]
        public string RejectionReason { get; set; }

        [NotMapped]
        public decimal TotalAmount => HoursWorked * HourlyRate;

        [StringLength(500)]
        [Column("DocumentFileName")]
        public string DocumentFileName { get; set; }

        [StringLength(1000)]
        [Column("DocumentPath")]
        public string DocumentPath { get; set; }

        [Column("DocumentSize")]
        public long DocumentSize { get; set; }
    }
}