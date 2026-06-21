using System;
using System.ComponentModel.DataAnnotations;

namespace LifeLine.Models
{
    public class Donor
    {
        [Key]
        public int DonorID { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [StringLength(15)]
        [Display(Name = "CNIC Number")]
        public string CNIC { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(10)]
        public string Gender { get; set; }

        [Required]
        [Range(50, 200)]
        public int Weight { get; set; }

        [Required]
        [StringLength(15)]
        public string Phone { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(50)]
        public string City { get; set; }

        [StringLength(100)]
        public string Area { get; set; }

        [Required]
        [StringLength(5)]
        [Display(Name = "Blood Group")]
        public string BloodGroup { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Last Donated")]
        public DateTime? LastDonated { get; set; }

        [Display(Name = "Total Donations")]
        public int TotalDonations { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime RegisteredOn { get; set; }
    }
}
