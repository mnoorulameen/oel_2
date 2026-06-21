using System;
using System.ComponentModel.DataAnnotations;

namespace LifeLine.Models
{

    public class EmergencyRequest
    {
        [Key]
        public int RequestID { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Patient Name")]
        public string PatientName { get; set; }

        [Required]
        [StringLength(5)]
        [Display(Name = "Blood Group")]
        public string BloodGroup { get; set; }

        [Required]
        [Range(1, 20)]
        [Display(Name = "Units Required")]
        public int UnitsRequired { get; set; }

        [Required]
        [StringLength(150)]
        public string Hospital { get; set; }

        [Required]
        [StringLength(50)]
        public string City { get; set; }

        [Required]
        [StringLength(15)]
        [Display(Name = "Contact Number")]
        public string ContactNumber { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime RequestedOn { get; set; }

        [StringLength(20)]
        public string Status { get; set; }
    }
}
